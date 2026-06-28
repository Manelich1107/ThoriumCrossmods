using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class BardBee2 : BardBee
{
	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		dustScale = 1.25f;
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
	}
}
