using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class QuakeGauntletPro4 : ModProjectile
{
	public int timerMax = 180;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 800;
		((Entity)((ModProjectile)this).Projectile).height = 800;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = timerMax;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.75f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.rotation = ((ModProjectile)this).Projectile.ai[0];
		if (((ModProjectile)this).Projectile.timeLeft == timerMax - 2)
		{
			((ModProjectile)this).Projectile.scale = 1.95f;
			((ModProjectile)this).Projectile.alpha = 50;
		}
		if (((ModProjectile)this).Projectile.timeLeft < timerMax - 2)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 3;
			if (((ModProjectile)this).Projectile.scale < 2f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.scale += 0.0025f;
			}
		}
	}
}
