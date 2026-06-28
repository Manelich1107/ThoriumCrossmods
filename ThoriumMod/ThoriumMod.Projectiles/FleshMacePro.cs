using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class FleshMacePro : FlailProBase
{
	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(16, 17f, 14f, 18f, 800f, 3f, 6f, 1f, 14f, 60, 10, 20, 10, 10f, 30f, 55f, ForwardFacing: true));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.scale = 1.1f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		int heal = damageDone / 20;
		if (heal > 0 && target.type != 488 && Utils.NextBool(Main.rand, 3))
		{
			Player obj = Main.player[((ModProjectile)this).Projectile.owner];
			obj.HealLife(heal);
			obj.AddBuff(ModContent.BuffType<LifeTransfusion>(), 300, false, false);
		}
	}

	public override void SafeAI(Player player, bool doFastThrowDust)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, doFastThrowDust ? 1 : 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width + 5, ((Entity)((ModProjectile)this).Projectile).height + 5, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.6f);
			Main.dust[DustID].noGravity = true;
			int DustID2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width + 5, ((Entity)((ModProjectile)this).Projectile).height + 5, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 0.9f);
			Main.dust[DustID2].noGravity = true;
		}
	}
}
