using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Donate;

public class SawbladeCursed : SawbladeItemBase
{
	public override int PrimaryIngredientType => 522;

	public override int PrimaryIngredientAmount => 4;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.SawbladeCursed>();
	}
}
