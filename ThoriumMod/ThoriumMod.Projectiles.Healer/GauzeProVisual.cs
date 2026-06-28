using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class GauzeProVisual : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.alpha = 40;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 14;
		fadeOutTime = 30;
	}
}
