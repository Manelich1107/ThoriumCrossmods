using Terraria.ModLoader;
using ThoriumMod.Walls.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class WhiteBannerWall : BannerBlockWallItemBase
{
	public override int BlockItem => ModContent.ItemType<WhiteBannerBlock>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.BannerBlocks.WhiteBannerWall>());
	}
}
