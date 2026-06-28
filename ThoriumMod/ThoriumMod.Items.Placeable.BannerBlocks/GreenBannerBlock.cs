using Terraria.ModLoader;
using ThoriumMod.Tiles.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class GreenBannerBlock : BannerBlockItemBase
{
	public override int WallItem => ModContent.ItemType<GreenBannerWall>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BannerBlocks.GreenBannerBlock>(), 0);
	}
}
