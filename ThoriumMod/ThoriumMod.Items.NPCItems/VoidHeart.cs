using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

public class VoidHeart : ModItem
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
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 30, 0);
		((ModItem)this).Item.rare = 5;
	}
}
