using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class BoneReaper : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 12;
		scytheSoulCharge = 1;
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 75, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BoneReaperPro>();
	}
}
