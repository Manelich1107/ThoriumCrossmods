using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Tracker;

public class ShameMedal : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = -11;
	}
}
