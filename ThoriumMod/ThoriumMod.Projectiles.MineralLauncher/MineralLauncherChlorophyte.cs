using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.MineralLauncher;

public class MineralLauncherChlorophyte : OreShot
{
	public override void SafeSetStaticDefaults()
	{
		ThoriumCacheHandler.MineralLauncherItemToProj[947] = ((ModProjectile)this).Type;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 8;
		((ModProjectile)this).Projectile.tileCollide = true;
		sharpnelType = 19f;
		damageBonus = 2f;
		dustType = 128;
	}
}
