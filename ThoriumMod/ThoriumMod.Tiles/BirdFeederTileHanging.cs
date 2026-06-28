using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Tiles;

public class BirdFeederTileHanging : BirdFeederTile
{
	public override BirdFeederTileEntity BaseTileEntity => ModContent.GetInstance<BirdFeederTileEntityHanging>();

	public override int ItemType => ModContent.ItemType<BirdFeederHanging>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.StyleWrapLimit = 4;
		TileObjectData.newTile.StyleMultiplier = 4;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.Origin = new Point16(1, 0);
		TileObjectData.newTile.AnchorBottom = default(AnchorData);
		TileObjectData.newTile.AnchorTop = new AnchorData((AnchorType)649, TileObjectData.newTile.Width, 0);
		TileObjectData.newTile.LavaDeath = true;
		TileObjectData.newTile.DrawYOffset = -2;
		TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook((Func<int, int, int, int, int, int, int>)BirdFeederTileEntity.PlacementPreviewHook_CheckIfCanPlace, 1, 0, true);
		TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook((Func<int, int, int, int, int, int, int>)((ModTileEntity)BaseTileEntity).Hook_AfterPlacement, -1, 0, false);
		TileObjectData.newTile.UsesCustomCanPlace = true;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.AnchorTop = new AnchorData((AnchorType)1024, TileObjectData.newTile.Width, 0);
		TileObjectData.newAlternate.DrawYOffset = -10;
		TileObjectData.addAlternate(0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		TileObjectData data = TileObjectData.GetTileData(tile);
		int num = i - ((Tile)(ref tile)).TileFrameX / 18 % data.Width;
		int topLeftY = j - ((Tile)(ref tile)).TileFrameY / 18 % data.Height;
		if (WorldGen.IsBelowANonHammeredPlatform(num, topLeftY))
		{
			offsetY -= 8;
		}
	}
}
