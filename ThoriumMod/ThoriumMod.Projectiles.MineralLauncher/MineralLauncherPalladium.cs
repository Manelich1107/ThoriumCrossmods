using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.MineralLauncher;

public class MineralLauncherPalladium : OreShot
{
	public override void SafeSetStaticDefaults()
	{
		ThoriumCacheHandler.MineralLauncherItemToProj[1104] = ((ModProjectile)this).Type;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 8;
		((ModProjectile)this).Projectile.tileCollide = true;
		sharpnelType = 14f;
		damageBonus = 1.375f;
		dustType = 144;
	}
}
