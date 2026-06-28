using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;

namespace ThoriumMod.Projectiles.Boss;

public class CountScream : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 142;
		((Entity)((ModProjectile)this).Projectile).height = 86;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 75;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 35;
		fadeOutSpeed = 30;
	}

	public override void AI()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			if (Main.netMode != 2)
			{
				ScreenShakeSystem.AddScreenShake(new ScreenShake(24, 3f, ((Entity)((ModProjectile)this).Projectile).Center));
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		if (((ModProjectile)this).Projectile.timeLeft < fadeOutTime)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 1.1333333f / (float)fadeOutTime;
		}
	}
}
