using Terraria.ModLoader;
using ThoriumMod.Walls.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class BlueBannerWall : BannerBlockWallItemBase
{
	public override int BlockItem => ModContent.ItemType<BlueBannerBlock>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.BannerBlocks.BlueBannerWall>());
	}
}
