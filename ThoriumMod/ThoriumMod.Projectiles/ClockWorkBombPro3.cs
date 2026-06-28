using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ClockWorkBombPro3 : ClockWorkBombPro2
{
	public override bool RandomInitRotation => false;

	public override void SetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.friendly = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<DistortedTimeEnemy>(), 60, false);
		target.immune[((ModProjectile)this).Projectile.owner] = 15;
	}

	public override void SafeAI()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation -= 0.02f;
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile slow = Main.projectile[i];
			if (((Entity)slow).active && slow.IsHostileAndModifiable() && ((Entity)slow).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 8100f)
			{
				if (slow.timeLeft > 120)
				{
					slow.timeLeft = 90;
				}
				((Entity)slow).velocity.X *= 0.25f;
				((Entity)slow).velocity.Y *= 0.25f;
			}
		}
		((ModProjectile)this).Projectile.ai[1] = -10f;
	}
}
