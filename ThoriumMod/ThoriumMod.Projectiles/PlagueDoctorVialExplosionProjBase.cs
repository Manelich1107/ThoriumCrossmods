using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public abstract class PlagueDoctorVialExplosionProjBase : ModProjectile
{
	public virtual int BuffType => 0;

	public virtual int BuffTime => 120;

	public virtual int AnimationSpeed => 2;

	public sealed override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 11;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.stopsDealingDamageAfterPenetrateHits = true;
		((ModProjectile)this).Projectile.scale = 1.2f;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 1;
		target.AddBuff(BuffType, BuffTime, false);
	}

	public override void AI()
	{
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > AnimationSpeed)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
