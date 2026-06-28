using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class SeashellCastanettessEffect : BardProjectile
{
	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 56;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.alpha = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).AIType = 14;
		fadeOutTime = 16;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.85f * (0.1f * (float)((ModProjectile)this).Projectile.timeLeft);
	}

	public override void AI()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Vector2 playerCenter = Main.player[((ModProjectile)this).Projectile.owner].RotatedRelativePoint(Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, true, true);
		((Entity)((ModProjectile)this).Projectile).Center = playerCenter;
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		if (((ModProjectile)this).Projectile.timeLeft < fadeOutTime)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 1f / (float)fadeOutTime;
		}
	}
}
