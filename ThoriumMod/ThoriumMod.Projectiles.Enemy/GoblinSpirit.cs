using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Enemy;

public class GoblinSpirit : ModProjectile
{
	public int SpriteDir => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.8f;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.spriteDirection = SpriteDir;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha += ((((ModProjectile)this).Projectile.ai[1] == 0f) ? 4 : (-4));
		if (((ModProjectile)this).Projectile.alpha > 160)
		{
			((ModProjectile)this).Projectile.ai[1] = 1f;
		}
		if (((ModProjectile)this).Projectile.alpha <= 0)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 5)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
