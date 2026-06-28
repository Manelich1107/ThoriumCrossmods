using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class HealerShieldNoSelf : HealerShield
{
	public override bool AllowPlayer(Player target)
	{
		return ((Entity)target).whoAmI != ((ModProjectile)this).Projectile.owner;
	}
}
