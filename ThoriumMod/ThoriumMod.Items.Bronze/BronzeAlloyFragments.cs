using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Bronze;

[LegacyName(new string[] { "BronzeFragments" })]
public class BronzeAlloyFragments : ModItem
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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 3;
	}
}
