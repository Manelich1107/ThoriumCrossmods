using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ThrownItems;

public class GasContainer : PlagueDoctorVialItemBase
{
	public override int PrimaryIngredientType => 331;

	public override int PrimaryIngredientAmount => 2;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GasContainerPro>();
	}
}
