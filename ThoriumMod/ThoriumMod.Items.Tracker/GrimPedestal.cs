using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Tracker;

public class GrimPedestal : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<GrimPedestalCrimson>();
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.GrimPedestal>(), 0);
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 0;
	}
}
