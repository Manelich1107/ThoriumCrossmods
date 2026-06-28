using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ThrownItems;

public class CorrosionBeaker : PlagueDoctorVialItemBase
{
	public override int PrimaryIngredientType => 2607;

	public override int PrimaryIngredientAmount => 1;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CorrosionBeakerPro>();
	}
}
