using Terraria.ModLoader;
using ThoriumMod.Items.Icy;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ThrownItems;

public class NitrogenVial : PlagueDoctorVialItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<IcyShard>();

	public override int PrimaryIngredientAmount => 3;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<NitrogenVialPro>();
	}
}
