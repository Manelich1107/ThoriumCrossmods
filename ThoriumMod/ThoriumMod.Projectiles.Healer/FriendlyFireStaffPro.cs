using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class FriendlyFireStaffPro : ThoriumProjectile
{
	public int empower;

	public int empowerTimer;

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.alpha = 175;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += 0.25f * (float)empower;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<GraniteSurge>(), 120, false);
		target.AddBuff(44, 120, false);
	}

	public override void AI()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 2; k++)
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, 0f, 0f, 100, default(Color), 1f + 0.1f * (float)empower);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0.2f;
			obj.noGravity = true;
		}
		int num235 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 156, 0f, 0f, 100, default(Color), 1f + 0.1f * (float)empower);
		Dust obj2 = Main.dust[num235];
		obj2.velocity *= 0.2f;
		obj2.noGravity = true;
		bool homing = ((ModProjectile)this).Projectile.ai[0] <= 0f;
		if (((ModProjectile)this).Projectile.MagicMissileAI(ref homing, 18f, 15f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[0] = (homing ? 0f : 1f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.3f * (float)((Entity)((ModProjectile)this).Projectile).direction;
		empowerTimer++;
		if (empower > 10)
		{
			empower = 10;
		}
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && target != player && target.statLife > 50 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 22500f && empowerTimer >= 30 && empower < 10)
			{
				empower++;
				empowerTimer = 0;
				target.statLife -= 5;
				for (int u = 0; u < 10; u++)
				{
					int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 156, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
					Main.dust[dust].noGravity = true;
				}
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 156, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
			Main.dust[dust].noGravity = true;
		}
	}
}
