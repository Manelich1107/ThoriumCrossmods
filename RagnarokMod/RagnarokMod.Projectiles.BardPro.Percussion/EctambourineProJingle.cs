using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class EctambourineProJingle : ShadeWoodTambourinePro2
{
	public override string Texture => "RagnarokMod/Items/BardItems/Percussion/Ectambourine";

	public override void SetBardDefaults()
	{
		((ShadeWoodTambourinePro2)this).SetBardDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ThoriumProjectile)this).fadeOutTime = 30;
		((ModProjectile)this).Projectile.penetrate = 3;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.damage -= ((ModProjectile)this).Projectile.damage / 10;
	}
}
