using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.MineralLauncher;

public class MineralLauncherLuminite : OreShot
{
	public override void SafeSetStaticDefaults()
	{
		ThoriumCacheHandler.MineralLauncherItemToProj[3460] = ((ModProjectile)this).Type;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 8;
		((ModProjectile)this).Projectile.tileCollide = true;
		sharpnelType = 20f;
		damageBonus = 3.5f;
		dustType = 229;
	}
}
