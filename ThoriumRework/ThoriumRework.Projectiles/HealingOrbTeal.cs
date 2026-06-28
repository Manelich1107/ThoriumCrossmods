using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumRework.Projectiles;

public class HealingOrbTeal : HealingOrbTeal
{
	public override string Texture => "ThoriumMod/Projectiles/Healer/HealingOrbTeal";

	public override int HealAmountMax => (int)((ModProjectile)this).Projectile.ai[2];
}
