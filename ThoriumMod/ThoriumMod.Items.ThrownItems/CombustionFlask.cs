using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ThrownItems;

public class CombustionFlask : PlagueDoctorVialItemBase
{
	public override int PrimaryIngredientType => 175;

	public override int PrimaryIngredientAmount => 2;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.CombustionFlask>();
	}
}
