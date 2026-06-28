using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.HealerItems;

public class UnholyShards : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 35);
		((ModItem)this).Item.rare = 1;
	}
}
