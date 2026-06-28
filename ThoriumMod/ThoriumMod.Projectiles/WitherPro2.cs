using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class WitherPro2 : ModProjectile
{
	public int timerMax = 180;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 256;
		((Entity)((ModProjectile)this).Projectile).height = 256;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = timerMax;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return new Color(0, 0, 0, 150) * 1f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		if (((ModProjectile)this).Projectile.timeLeft == timerMax)
		{
			((ModProjectile)this).Projectile.scale = 0.06f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == timerMax - 2)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		if (((ModProjectile)this).Projectile.timeLeft < timerMax - 40)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale -= 0.002f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 15;
		}
		else
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.scale += 0.002f;
		}
		if (((ModProjectile)this).Projectile.scale < 0.06f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
