using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class ScytheofUndoingPro5 : ModProjectile
{
	public Color colorChoice = new Color(0, 0, 0, 0);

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
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return colorChoice * 1f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			colorChoice = new Color(175, 25, 25, 175);
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			colorChoice = new Color(0, 0, 0, 175);
			if (((ModProjectile)this).Projectile.timeLeft == timerMax)
			{
				((ModProjectile)this).Projectile.scale = 1.25f;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha -= 6;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.scale -= 0.03f;
		if (((ModProjectile)this).Projectile.scale <= 0.1f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
