using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class CosmicFluxStaffPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).AIType = 14;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 600;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * 0.75f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 900f && ((ModProjectile)this).Projectile.penetrate != 1)
				{
					player.AddBuff(ModContent.BuffType<CosmicFluxStaffDamageBuff>(), 180, true, false);
					player.ClearBuff(ModContent.BuffType<CosmicFluxStaffHealBuff>());
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((Entity)player).whoAmI, 8f, (float)((Entity)target).whoAmI, 0f);
					Projectile projectile = ((ModProjectile)this).Projectile;
					projectile.penetrate--;
					break;
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft > 595)
		{
			((ModProjectile)this).Projectile.alpha = 255;
			return;
		}
		((ModProjectile)this).Projectile.alpha = 0;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.darkAura)
		{
			((ModProjectile)this).Projectile.frame = 2;
			for (int num363 = 0; num363 < 3; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 255, default(Color), 1.5f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Main.dust[num366].noGravity = true;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0f;
			}
		}
		else if (thoriumPlayer.buffCosmicFluxStaffDamage)
		{
			((ModProjectile)this).Projectile.frame = 0;
			for (int i = 0; i < 3; i++)
			{
				float num367 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num368 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int num369 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 74, 0f, 0f, 255, default(Color), 1.5f);
				Main.dust[num369].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num367;
				Main.dust[num369].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num368;
				Main.dust[num369].noGravity = true;
				Dust obj2 = Main.dust[num369];
				obj2.velocity *= 0f;
			}
		}
		else if (thoriumPlayer.buffCosmicFluxStaffHeal || !thoriumPlayer.buffCosmicFluxStaffDamage)
		{
			((ModProjectile)this).Projectile.frame = 1;
			for (int j = 0; j < 3; j++)
			{
				float num370 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)j;
				float num371 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)j;
				int num372 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[num372].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num370;
				Main.dust[num372].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num371;
				Main.dust[num372].noGravity = true;
				Dust obj3 = Main.dust[num372];
				obj3.velocity *= 0f;
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		obj.AddBuff(ModContent.BuffType<CosmicFluxStaffHealBuff>(), 180, true, false);
		obj.ClearBuff(ModContent.BuffType<CosmicFluxStaffDamageBuff>());
		ThoriumPlayer thoriumPlayer = obj.GetThoriumPlayer();
		if (thoriumPlayer.darkAura)
		{
			target.AddBuff(ModContent.BuffType<LightCurse>(), 120, false);
			for (int u = 0; u < 15; u++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 27, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
		}
		else if (thoriumPlayer.buffCosmicFluxStaffDamage)
		{
			for (int i = 0; i < 15; i++)
			{
				int dust2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 74, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
			}
		}
		else if (thoriumPlayer.buffCosmicFluxStaffHeal || !thoriumPlayer.buffCosmicFluxStaffDamage)
		{
			for (int j = 0; j < 15; j++)
			{
				int dust3 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.5f);
				Main.dust[dust3].noGravity = true;
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		if (thoriumPlayer.darkAura)
		{
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 255, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
		}
		else if (thoriumPlayer.buffCosmicFluxStaffDamage)
		{
			for (int i = 0; i < 10; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 74, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 255, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
			}
		}
		else if (thoriumPlayer.buffCosmicFluxStaffHeal || !thoriumPlayer.buffCosmicFluxStaffDamage)
		{
			for (int j = 0; j < 10; j++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.5f);
				Main.dust[dust3].noGravity = true;
			}
		}
		return true;
	}
}
