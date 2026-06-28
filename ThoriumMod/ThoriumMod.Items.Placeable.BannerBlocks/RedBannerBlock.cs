using Terraria.ModLoader;
using ThoriumMod.Tiles.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class RedBannerBlock : BannerBlockItemBase
{
	public override int WallItem => ModContent.ItemType<RedBannerWall>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BannerBlocks.RedBannerBlock>(), 0);
	}
}
