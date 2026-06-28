using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class GildedFlyingFlute : FlyingFlute
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}
}
