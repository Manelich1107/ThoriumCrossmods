using Terraria.ModLoader;
using ThoriumMod.Tiles.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class WhiteBannerBlock : BannerBlockItemBase
{
	public override int WallItem => ModContent.ItemType<WhiteBannerWall>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BannerBlocks.WhiteBannerBlock>(), 0);
	}
}
