using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class YewVisual : ThoriumProjectile
{
	public bool fade;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 70;
		((Entity)((ModProjectile)this).Projectile).height = 36;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 12;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (modPlayer.yewCharge != 4)
		{
			((ModProjectile)this).Projectile.frame = modPlayer.yewCharge;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((Entity)((ModProjectile)this).Projectile).position.Y += 46f;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (modPlayer.yewChargeTimer > 0)
		{
			fade = false;
			((ModProjectile)this).Projectile.timeLeft = 100;
			((ModProjectile)this).Projectile.alpha = 0;
		}
		else if (!fade)
		{
			((ModProjectile)this).Projectile.timeLeft = 35;
			fade = true;
		}
	}

	public override void PostAI()
	{
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		int delay = ((((ModProjectile)this).Projectile.frame == 4) ? 12 : 0);
		if (thoriumPlayer.yewCharge >= 4)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 4 + delay)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 6)
			{
				((ModProjectile)this).Projectile.frame = 4;
			}
		}
	}
}
