using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class SpiritualPro2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.light = 0.4f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		int heal = (Main.hardMode ? 50 : 25);
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && (target.friendly || target.CountsAsACritter) && target.life < target.lifeMax && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 360000f)
			{
				target.HealLife(heal);
			}
		}
	}
}
