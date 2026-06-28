using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class ChlorophyteTomahawkPro : TomahawkProBase
{
	public override int DustType => 128;

	public override int DustAmount => 10;

	public override int DustAlpha => 100;

	public override float VelocityMultiplier => 0.975f;

	public override int Penetration => 2 * base.Penetration;

	public override int TimeLeftToRotateSlow => 2 * base.TimeLeftToRotateSlow;

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(20, 300, false);
		target.immune[((ModProjectile)this).Projectile.owner] = 8;
	}
}
