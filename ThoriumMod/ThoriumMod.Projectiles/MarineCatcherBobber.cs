using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class MarineCatcherBobber : ModProjectile
{
	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(361);
	}
}
