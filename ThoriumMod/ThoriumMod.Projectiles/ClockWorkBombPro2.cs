using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class ClockWorkBombPro2 : ClockWorkBombPro1
{
	public override void SafeAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.1f;
	}
}
