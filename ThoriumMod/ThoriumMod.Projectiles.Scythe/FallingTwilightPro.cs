using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class FallingTwilightPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(120f);
		dustOffset = new Vector2(-24f, 2f);
		dustCount = 2;
		dustType = 173;
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.5f;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!target.IsHostile())
		{
			return;
		}
		for (int k = 0; k < 255; k++)
		{
			Player newTarget = Main.player[k];
			if (((Entity)newTarget).active && newTarget != player && ((Entity)newTarget).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 160000f)
			{
				newTarget.AddBuff(ModContent.BuffType<TwilightBoost>(), 300, false, false);
				for (int u = 0; u < 5; u++)
				{
					int dust = Dust.NewDust(((Entity)newTarget).position, ((Entity)newTarget).width, ((Entity)newTarget).height, 65, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
					Main.dust[dust].noGravity = true;
				}
			}
		}
	}
}
