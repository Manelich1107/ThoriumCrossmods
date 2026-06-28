using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class TheMawPro2 : TheMawPro
{
	public override bool IsChild => true;

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 32);
	}
}
