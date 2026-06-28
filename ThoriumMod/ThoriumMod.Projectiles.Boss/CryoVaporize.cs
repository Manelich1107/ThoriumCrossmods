using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class CryoVaporize : CoreVaporizeBase
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModProjectile)this).Projectile.coldDamage = true;
		buffType = 46;
		buffTime = 120;
		onHitPlayerDustType = 61;
	}
}
