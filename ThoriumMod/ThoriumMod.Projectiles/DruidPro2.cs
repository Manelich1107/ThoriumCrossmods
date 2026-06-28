using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class DruidPro2 : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		fadeOutTime = 20;
		fadeInSpeed = 10;
		forwardRotation = true;
	}
}
