using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class HealNoBonusNoEffects : Heal
{
	public override string Texture => "ThoriumMod/Empty";

	public override void AI()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Player healedTarget = Main.player[(int)((ModProjectile)this).Projectile.ai[1]];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)healedTarget).Center;
		int rawHeal = (int)((ModProjectile)this).Projectile.ai[0];
		((ModProjectile)this).Projectile.ThoriumHeal(rawHeal, 30f, onHealEffects: false, bonusHealing: false, null, null, ((Entity)healedTarget).whoAmI);
	}
}
