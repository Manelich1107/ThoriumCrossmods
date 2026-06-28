using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class FallingChandelierFire2 : FallingChandelierFire1
{
	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 14;
	}
}
