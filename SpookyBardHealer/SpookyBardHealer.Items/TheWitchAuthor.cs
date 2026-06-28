using SpookyBardHealer.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace SpookyBardHealer.Items;

public class TheWitchAuthor : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::SpookyBardHealer.Tiles.TheWitchAuthor>(), 0);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
	}
}
