using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class InsanityDamage : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	private int IgnoreIndex => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (((Entity)target).whoAmI == IgnoreIndex)
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}
}
