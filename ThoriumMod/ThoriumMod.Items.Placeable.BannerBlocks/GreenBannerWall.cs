using Terraria.ModLoader;
using ThoriumMod.Walls.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class GreenBannerWall : BannerBlockWallItemBase
{
	public override int BlockItem => ModContent.ItemType<GreenBannerBlock>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.BannerBlocks.GreenBannerWall>());
	}
}
