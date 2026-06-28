using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumRework.Projectiles;

public class HealingOrbYellow : HealingOrbYellow
{
	public override string Texture => "ThoriumMod/Projectiles/Healer/HealingOrbYellow";

	public override int HealAmountMax => (int)((ModProjectile)this).Projectile.ai[2];
}
