using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class NeptuneHook : BaseHook
{
	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 24;
	}

	public override float GrappleRange()
	{
		return 480f;
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 4;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 18f;
	}

	public override bool? CanUseGrapple(Player player)
	{
		int hooksOut = 0;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			if (((Entity)Main.projectile[i]).active && Main.projectile[i].owner == Main.myPlayer && Main.projectile[i].type == ((ModProjectile)this).Projectile.type && Main.projectile[i].ai[0] != 2f)
			{
				hooksOut++;
			}
		}
		if (hooksOut > 1)
		{
			return false;
		}
		return true;
	}
}
