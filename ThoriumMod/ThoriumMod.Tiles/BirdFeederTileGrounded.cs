using System;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Tiles;

public class BirdFeederTileGrounded : BirdFeederTile
{
	public override BirdFeederTileEntity BaseTileEntity => ModContent.GetInstance<BirdFeederTileEntityGrounded>();

	public override int ItemType => ModContent.ItemType<BirdFeederGrounded>();

	public override void SafeSetStaticDefaults()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.StyleWrapLimit = 4;
		TileObjectData.newTile.StyleMultiplier = 4;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook((Func<int, int, int, int, int, int, int>)BirdFeederTileEntity.PlacementPreviewHook_CheckIfCanPlace, 1, 0, true);
		TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook((Func<int, int, int, int, int, int, int>)((ModTileEntity)BaseTileEntity).Hook_AfterPlacement, -1, 0, false);
		TileObjectData.newTile.UsesCustomCanPlace = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
	}
}
