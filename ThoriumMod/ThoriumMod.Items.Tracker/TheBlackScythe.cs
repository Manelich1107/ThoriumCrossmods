using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "BlackScythe" })]
public class TheBlackScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.crit = 4;
		((ModItem)this).Item.damage = 20;
		scytheSoulCharge = 2;
		shadowDamage = true;
		((Entity)((ModItem)this).Item).width = 64;
		((Entity)((ModItem)this).Item).height = 58;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheBlackScythePro>();
	}
}
