using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class LodeStoneBreakerPro : FlailProBase
{
	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(12, 22f, 22f, 26f, 800f, 3f, 6f, 1f, 14f, 60, 10, 15));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.scale = 1.1f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Sundered>(), 240, false);
	}

	public override void SafeAI(Player player, bool doFastThrowDust)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, doFastThrowDust ? 1 : 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width + 5, ((Entity)((ModProjectile)this).Projectile).height + 5, 9, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.2f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
