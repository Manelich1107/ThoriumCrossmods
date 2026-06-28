using Terraria.ModLoader;
using ThoriumMod.Tiles.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class PurpleBannerBlock : BannerBlockItemBase
{
	public override int WallItem => ModContent.ItemType<PurpleBannerWall>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BannerBlocks.PurpleBannerBlock>(), 0);
	}
}
