using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class MorningDewPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(100f);
		dustCount = 2;
		dustType = ModContent.DustType<HarbingerDust>();
		dustOffset = new Vector2(-8f, 8f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.alpha = 100;
		dust.scale = 1.3f;
	}

	public override void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (!target.IsHostile())
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 255; k++)
		{
			Player newTarget = Main.player[k];
			if (((Entity)newTarget).active && !newTarget.dead && newTarget != player && newTarget.statLife < newTarget.statLifeMax2 && ((Entity)newTarget).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 160000f)
			{
				Projectile.NewProjectile(source, ((Entity)newTarget).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((Entity)player).whoAmI, 0f, (float)((Entity)newTarget).whoAmI, 0f);
				for (int u = 0; u < 10; u++)
				{
					int dust = Dust.NewDust(((Entity)newTarget).position, ((Entity)newTarget).width, ((Entity)newTarget).height, dustType, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
					Main.dust[dust].noGravity = true;
				}
			}
		}
	}
}
