using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Donate;

public class SawbladeIchor : SawbladeItemBase
{
	public override int PrimaryIngredientType => 1332;

	public override int PrimaryIngredientAmount => 4;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.SawbladeIchor>();
	}
}
