using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class MushroomHookProjectile : BaseHook
{
	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 24;
	}

	public override float GrappleRange()
	{
		return 480f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 3;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 18f;
	}
}
