using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class Opal : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.GeodeDrops[((ModItem)this).Item.type] = (3, 7);
		Sets.ShimmerTransformToItem[((ModItem)this).Item.type] = ModContent.ItemType<Aquamarine>();
		((ModItem)this).Item.ResearchUnlockCount = 15;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<PlacedGem>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 8, 75);
		((ModItem)this).Item.rare = 0;
	}
}
