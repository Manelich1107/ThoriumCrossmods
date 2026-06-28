using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class TheSnowballPro : FlailProBase
{
	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(12, 11f, 8f, 12f));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(44, 60, false);
		}
	}
}
