using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

/// <summary>
/// Also acts as a base class for toilet <see cref="T:ThoriumMod.Tiles.FurnitureToilet" /> because they are basically the same thing
/// </summary>
public class FurnitureChair : ModTile
{
	public const int NextStyleHeight = 38;

	public sealed override void SetStaticDefaults()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.CanBeSatOnForNPCs[((ModBlockType)this).Type] = true;
		Sets.CanBeSatOnForPlayers[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.newTile.Direction = (TileObjectDirection)1;
		TileObjectData.newTile.StyleWrapLimit = 2;
		TileObjectData.newTile.StyleMultiplier = 2;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Direction = (TileObjectDirection)2;
		TileObjectData.addAlternate(1);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsChair);
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), GetMapEntryName());
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 15 };
		SafeSetStaticDefaults();
	}

	public virtual LocalizedText GetMapEntryName()
	{
		return Language.GetText("MapObject.Chair");
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return settings.player.IsWithinSnappngRangeToTile(i, j, 40);
	}

	public sealed override void ModifySittingTargetInfo(int i, int j, ref TileRestingInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(i, j);
		info.TargetDirection = -1;
		if (((Tile)(ref tile)).TileFrameX != 0)
		{
			info.TargetDirection = 1;
		}
		info.AnchorTilePosition.X = i;
		info.AnchorTilePosition.Y = j;
		if (((Tile)(ref tile)).TileFrameY % 38 == 0)
		{
			info.AnchorTilePosition.Y++;
		}
		SafeModifySittingTargetInfo(i, j, ref info);
	}

	public virtual void SafeModifySittingTargetInfo(int i, int j, ref TileRestingInfo info)
	{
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
			int style = ((Tile)(ref tile)).TileFrameY / 38;
			int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
			if (item > 0)
			{
				player.cursorItemIconID = item;
			}
			if (((Tile)(ref tile)).TileFrameX / 18 < 1)
			{
				player.cursorItemIconReversed = true;
			}
		}
	}
}
