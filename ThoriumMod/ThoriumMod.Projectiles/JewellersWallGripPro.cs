using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class JewellersWallGripPro : BaseHook
{
	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 16;
	}

	public override float GrappleRange()
	{
		return 475f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 2;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 15f;
	}
}
