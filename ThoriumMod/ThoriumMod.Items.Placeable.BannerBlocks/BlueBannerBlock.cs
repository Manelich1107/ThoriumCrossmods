using Terraria.ModLoader;
using ThoriumMod.Tiles.BannerBlocks;

namespace ThoriumMod.Items.Placeable.BannerBlocks;

public class BlueBannerBlock : BannerBlockItemBase
{
	public override int WallItem => ModContent.ItemType<BlueBannerWall>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BannerBlocks.BlueBannerBlock>(), 0);
	}
}
