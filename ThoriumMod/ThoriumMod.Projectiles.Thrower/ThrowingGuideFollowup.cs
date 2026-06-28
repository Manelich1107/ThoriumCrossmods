using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

/// <summary>
/// ai0 is used to only deal damage to the specific enemies' whoAmI
/// </summary>
public class ThrowingGuideFollowup : ModProjectile
{
	public int HitIndex => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (HitIndex != ((Entity)target).whoAmI)
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}
}
