using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class FallingChandelierFire3 : FallingChandelierFire1
{
	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 12;
	}
}
