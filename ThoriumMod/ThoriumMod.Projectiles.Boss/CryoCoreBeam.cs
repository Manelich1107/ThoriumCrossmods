using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class CryoCoreBeam : CoreBeamBase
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
	}
}
