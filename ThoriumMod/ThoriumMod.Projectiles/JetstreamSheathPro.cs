using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class JetstreamSheathPro : ThoriumProjectile
{
	public int timerMax = 90;

	public int colorLoss;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1200;
		((Entity)((ModProjectile)this).Projectile).height = 1200;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = timerMax;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255 - colorLoss, 255 - colorLoss, 255) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector2 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitX);
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(vector2);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + vector2 * 0.5f;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.scale = 0.1f;
		}
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 30f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.scale -= 0.002f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 15;
			colorLoss += 20;
		}
		else
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.scale += 0.002f;
		}
		if (((ModProjectile)this).Projectile.scale < 0.075f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
