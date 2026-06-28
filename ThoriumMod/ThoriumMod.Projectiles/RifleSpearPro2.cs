using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class RifleSpearPro2 : RifleSpearPro
{
	public override string Texture => "ThoriumMod/Projectiles/RifleSpearPro2";

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
	}
}
