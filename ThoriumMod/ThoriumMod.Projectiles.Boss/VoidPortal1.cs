using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

/// <summary>
/// Visual counterpart to <see cref="T:ThoriumMod.Projectiles.Boss.VoidPortal2" /> but rotates in another direction
/// </summary>
public class VoidPortal1 : VoidPortalBase
{
	public override void SafeAI(Player player)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.12f;
	}
}
