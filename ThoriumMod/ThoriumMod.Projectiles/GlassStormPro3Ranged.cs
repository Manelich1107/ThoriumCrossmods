using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GlassStormPro3Ranged : GlassStormPro3
{
	public override string Texture => "ThoriumMod/Projectiles/GlassStormPro3";

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
	}
}
