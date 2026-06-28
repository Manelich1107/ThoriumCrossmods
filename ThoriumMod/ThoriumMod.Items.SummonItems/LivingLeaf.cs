using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.SummonItems;

public class LivingLeaf : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<LivingLeafTile>(), 0);
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.scale = 0.8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 10);
		((ModItem)this).Item.rare = 0;
	}
}
