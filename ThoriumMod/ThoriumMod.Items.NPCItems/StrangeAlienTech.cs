using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

[LegacyName(new string[] { "AlienTech" })]
public class StrangeAlienTech : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 15, 0);
		((ModItem)this).Item.rare = 2;
	}
}
