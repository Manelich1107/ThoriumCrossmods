using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class BudBombPro3 : ThoriumProjectile
{
	public bool shift;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 240;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 10;
		target.AddBuff(70, 60, false);
	}

	public override void AI()
	{
		if (!shift)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.05f;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= 0.05f;
		}
		if (((ModProjectile)this).Projectile.rotation > 1.35f && !shift)
		{
			shift = true;
		}
		if (((ModProjectile)this).Projectile.rotation <= -1.35f)
		{
			shift = false;
		}
		if (((ModProjectile)this).Projectile.timeLeft > (int)(300f - ((ModProjectile)this).Projectile.ai[1]))
		{
			((ModProjectile)this).Projectile.timeLeft = (int)(300f - ((ModProjectile)this).Projectile.ai[1]);
		}
	}
}
