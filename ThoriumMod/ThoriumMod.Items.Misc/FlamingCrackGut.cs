using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

public class FlamingCrackGut : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.CanBePlacedOnWeaponRacks[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 3;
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
