using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class FurnitureBed : ModTile
{
	public const int NextStyleHeight = 36;

	public override void SetStaticDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.CanBeSleptIn[((ModBlockType)this).Type] = true;
		Sets.InteractibleByNPCs[((ModBlockType)this).Type] = true;
		Sets.IsValidSpawnPoint[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style4x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsChair);
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), Lang.GetItemName(224));
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 79 };
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void ModifySmartInteractCoords(ref int width, ref int height, ref int frameWidth, ref int frameHeight, ref int extraY)
	{
		width = 2;
		height = 2;
	}

	public override void ModifySleepingTargetInfo(int i, int j, ref TileRestingInfo info)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int num = ((Tile)(ref tile)).TileFrameY / 36;
		if (num == 14)
		{
			info.VisualOffset.Y += 4f;
		}
		if (num == 10)
		{
			info.VisualOffset.Y += 2f;
		}
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int spawnX = i - ((Tile)(ref tile)).TileFrameX / 18 + ((((Tile)(ref tile)).TileFrameX >= 72) ? 5 : 2);
		int spawnY = j + 2;
		if (((Tile)(ref tile)).TileFrameY % 36 != 0)
		{
			spawnY--;
		}
		if (!Player.IsHoveringOverABottomSideOfABed(i, j))
		{
			if (player.IsWithinSnappngRangeToTile(i, j, 96))
			{
				player.GamepadEnableGrappleCooldown();
				((PlayerSleepingHelper)(ref player.sleeping)).StartSleeping(player, i, j);
			}
		}
		else
		{
			player.FindSpawn();
			if (player.SpawnX == spawnX && player.SpawnY == spawnY)
			{
				player.RemoveSpawn();
				Main.NewText(Language.GetTextValue("Game.SpawnPointRemoved"), byte.MaxValue, (byte)240, (byte)20);
			}
			else if (Player.CheckSpawn(spawnX, spawnY))
			{
				player.ChangeSpawn(spawnX, spawnY);
				Main.NewText(Language.GetTextValue("Game.SpawnPointSet"), byte.MaxValue, (byte)240, (byte)20);
			}
		}
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		Player player = Main.LocalPlayer;
		if (!Player.IsHoveringOverABottomSideOfABed(i, j))
		{
			if (player.IsWithinSnappngRangeToTile(i, j, 96))
			{
				player.noThrow = 2;
				player.cursorItemIconEnabled = true;
				player.cursorItemIconID = 5013;
			}
			return;
		}
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		int style = ((Tile)(ref tile)).TileFrameY / 36;
		int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
		if (item > 0)
		{
			player.cursorItemIconID = item;
		}
	}
}
