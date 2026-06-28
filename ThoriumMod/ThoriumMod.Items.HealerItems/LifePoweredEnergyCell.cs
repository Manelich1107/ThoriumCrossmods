using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "LifeCell" })]
public class LifePoweredEnergyCell : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = 5;
	}
}
