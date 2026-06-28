using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ThrownItems;

public class PlasmaVial : PlagueDoctorVialItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<SolarPebble>();

	public override int PrimaryIngredientAmount => 2;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 64;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 68);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PlasmaVialPro>();
	}
}
