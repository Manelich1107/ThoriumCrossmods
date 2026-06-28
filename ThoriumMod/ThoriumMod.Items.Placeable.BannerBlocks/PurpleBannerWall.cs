using Terraria.ModLoader;
using ThoriumMod.Walls.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class PurpleBannerWall : BannerBlockWallItemBase
{
	public override int BlockItem => ModContent.ItemType<PurpleBannerBlock>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.BannerBlocks.PurpleBannerWall>());
	}
}
