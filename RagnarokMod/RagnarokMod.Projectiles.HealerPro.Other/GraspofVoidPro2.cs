using Microsoft.Xna.Framework;
using RagnarokMod.Dusts;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class GraspofVoidPro2 : ModProjectile, ILocalizedModType, IModType
{
	private int spacer = 0;

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(153, 600, false);
	}

	public override void AI()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		spacer++;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Main.rand, -1.25f, 1.25f);
		((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Main.rand, -1.25f, 1.25f);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		((ModProjectile)this).Projectile.scale = 1f - ((ModProjectile)this).Projectile.localAI[0];
		((Entity)((ModProjectile)this).Projectile).width = (int)(20.0 * (double)((ModProjectile)this).Projectile.scale);
		((Entity)((ModProjectile)this).Projectile).height = ((Entity)((ModProjectile)this).Projectile).width;
		((Entity)((ModProjectile)this).Projectile).position.X = center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = center.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		if ((double)((ModProjectile)this).Projectile.localAI[0] < 0.1)
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.01f;
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.025f;
		}
		if ((double)((ModProjectile)this).Projectile.localAI[0] >= 0.949999988079071)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if ((double)((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 16.0)
		{
			((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Normalize();
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 16f;
		}
		if (!((double)((ModProjectile)this).Projectile.scale >= 1.0) && spacer == 3)
		{
			for (int index1 = 0; (double)index1 < (double)((ModProjectile)this).Projectile.scale; index1++)
			{
				int index2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<TemplateDust>(), ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 100, new Color(10, 10, 10), 0.75f);
				Main.dust[index2].position = (Main.dust[index2].position + ((Entity)((ModProjectile)this).Projectile).Center) / 2f;
				Main.dust[index2].noGravity = true;
				Dust obj = Main.dust[index2];
				obj.velocity *= 0.1f;
				Dust obj2 = Main.dust[index2];
				obj2.velocity -= ((Entity)((ModProjectile)this).Projectile).velocity * (1.3f - ((ModProjectile)this).Projectile.scale);
				Main.dust[index2].fadeIn = 100 + ((ModProjectile)this).Projectile.owner;
				Dust obj3 = Main.dust[index2];
				obj3.scale += ((ModProjectile)this).Projectile.scale * 0.5f;
			}
			spacer = 0;
		}
	}
}
