using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GraniteControlRodBobber : ModProjectile
{
	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(361);
		((ModProjectile)this).DrawOriginOffsetY = -2;
	}
}
