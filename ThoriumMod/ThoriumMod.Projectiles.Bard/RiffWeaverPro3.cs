using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class RiffWeaverPro3 : BardProjectile
{
	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 78;
		((Entity)((ModProjectile)this).Projectile).height = 76;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 30;
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((ModProjectile)this).Projectile.ai[0] == 1f) ? 0.0075f : (-0.0075f));
	}
}
