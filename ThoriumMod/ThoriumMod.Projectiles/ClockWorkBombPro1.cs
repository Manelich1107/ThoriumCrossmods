using System;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class ClockWorkBombPro1 : ThoriumProjectile
{
	public virtual bool RandomInitRotation => true;

	public sealed override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 168;
		((Entity)((ModProjectile)this).Projectile).height = 168;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.timeLeft = 45;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 40;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void AI()
	{
		if (RandomInitRotation && ((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			((ModProjectile)this).Projectile.rotation = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
		}
		SafeAI();
	}

	public virtual void SafeAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.2f;
	}
}
