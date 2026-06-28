using Terraria.ModLoader;
using ThoriumMod.Tiles.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class YellowBannerBlock : BannerBlockItemBase
{
	public override int WallItem => ModContent.ItemType<YellowBannerWall>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BannerBlocks.YellowBannerBlock>(), 0);
	}
}
