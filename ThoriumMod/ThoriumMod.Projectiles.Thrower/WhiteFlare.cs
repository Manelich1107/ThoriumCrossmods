using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class WhiteFlare : ModProjectile
{
	public bool decide;

	public int choice;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 120;
		((Entity)((ModProjectile)this).Projectile).height = 120;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.light = 0.5f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 14;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 1;
	}

	public override void AI()
	{
		if (!decide)
		{
			choice = Main.rand.Next(2);
			decide = true;
		}
		if (choice == 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.2f;
			((ModProjectile)this).Projectile.spriteDirection = 1;
		}
		if (choice == 1)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= 0.2f;
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		if (((ModProjectile)this).Projectile.penetrate < 2)
		{
			((ModProjectile)this).Projectile.friendly = false;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 20)
		{
			((ModProjectile)this).Projectile.scale = 0.8f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 18)
		{
			((ModProjectile)this).Projectile.scale = 1f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 12)
		{
			((ModProjectile)this).Projectile.scale = 0.6f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 6)
		{
			((ModProjectile)this).Projectile.scale = 0.4f;
		}
	}
}
