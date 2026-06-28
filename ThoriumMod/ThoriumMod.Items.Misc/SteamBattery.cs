using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "Battery" })]
public class SteamBattery : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
		Sets.IsSpecialist[((ModItem)this).Item.ammo] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 5);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = 0;
		((ModItem)this).Item.ammo = ((ModItem)this).Item.type;
	}
}
