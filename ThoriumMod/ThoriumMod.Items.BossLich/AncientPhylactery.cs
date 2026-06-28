using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.BossLich;

public class AncientPhylactery : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 11;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.AncientPhylactery>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 0;
	}
}
