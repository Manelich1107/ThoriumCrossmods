using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ThrownItems;

public class AphrodisiacVial : PlagueDoctorVialItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<LifeQuartz>();

	public override int PrimaryIngredientAmount => 1;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AphrodisiacVialPro>();
	}
}
