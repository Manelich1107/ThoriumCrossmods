using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class AquamarineHookPro : BaseHook
{
	public override void SafeSetStaticDefaults()
	{
		Sets.SingleGrappleHook[((ModProjectile)this).Type] = true;
	}

	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
	}

	public override float GrappleRange()
	{
		return 350f;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 12.25f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 1;
	}
}
