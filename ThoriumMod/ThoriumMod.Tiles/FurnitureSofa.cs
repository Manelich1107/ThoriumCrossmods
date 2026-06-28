using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class FurnitureSofa : ModTile
{
	public const int Height = 38;

	public const int NextStyleWidth = 54;

	public override void SetStaticDefaults()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.CanBeSatOnForPlayers[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 89 };
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsChair);
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), Lang.GetItemName(335));
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return settings.player.IsWithinSnappngRangeToTile(i, j, 40);
	}

	public override void ModifySittingTargetInfo(int i, int j, ref TileRestingInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(i, j);
		info.TargetDirection = info.RestingEntity.direction;
		info.DirectionOffset = 0;
		Vector2 leftOffset = default(Vector2);
		((Vector2)(ref leftOffset))._002Ector(-4f, 2f);
		Vector2 rightOffset = default(Vector2);
		((Vector2)(ref rightOffset))._002Ector(4f, 2f);
		Vector2 centerOffset = default(Vector2);
		((Vector2)(ref centerOffset))._002Ector(0f, 2f);
		centerOffset.Y = (leftOffset.Y = (rightOffset.Y = 1f));
		Vector2 bonusOffset = Vector2.Zero;
		bonusOffset.X = 1f;
		info.FinalOffset.X = -1f;
		info.AnchorTilePosition.X = i;
		info.AnchorTilePosition.Y = j;
		if (((Tile)(ref tile)).TileFrameY % 38 == 0)
		{
			info.AnchorTilePosition.Y++;
		}
		if ((((Tile)(ref tile)).TileFrameX % 54 == 0 && info.TargetDirection == -1) || (((Tile)(ref tile)).TileFrameX % 54 == 36 && info.TargetDirection == 1))
		{
			info.VisualOffset = leftOffset;
		}
		else if ((((Tile)(ref tile)).TileFrameX % 54 == 0 && info.TargetDirection == 1) || (((Tile)(ref tile)).TileFrameX % 54 == 36 && info.TargetDirection == -1))
		{
			info.VisualOffset = rightOffset;
		}
		else
		{
			info.VisualOffset = centerOffset;
		}
		ref Vector2 visualOffset = ref info.VisualOffset;
		visualOffset += bonusOffset;
	}

	public override bool RightClick(int i, int j)
	{
		Player player = Main.LocalPlayer;
		if (player.IsWithinSnappngRangeToTile(i, j, 40))
		{
			player.GamepadEnableGrappleCooldown();
			((PlayerSittingHelper)(ref player.sitting)).SitDown(player, i, j);
		}
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.IsWithinSnappngRangeToTile(i, j, 40))
		{
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			Tile tile = ((Tilemap)(ref Main.tile))[i, j];
			int style = ((Tile)(ref tile)).TileFrameX / 54;
			int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
			if (item > 0)
			{
				player.cursorItemIconID = item;
			}
		}
	}
}
