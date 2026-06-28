using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class HolyFirePro2 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 176;
		((Entity)((ModProjectile)this).Projectile).height = 176;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 50) * 1f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (target.IsHostile())
		{
			for (int k = 0; k < 255; k++)
			{
				Player other = Main.player[k];
				if (((Entity)other).active && !other.dead && other != player && other.statLife < other.statLifeMax2 && ((Entity)other).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 62500f)
				{
					other.GetThoriumPlayer().SetLifeRecoveryEffect(LifeRecoveryEffectType.Generic, 300, request: true);
				}
			}
		}
		if (player.GetThoriumPlayer().darkAura)
		{
			target.AddBuff(153, 180, false);
			for (int i = 0; i < 10; i++)
			{
				int dust = Dust.NewDust(((Entity)target).position, 20, 20, 173, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.8f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			target.AddBuff(ModContent.BuffType<Singed>(), 180, false);
			for (int j = 0; j < 10; j++)
			{
				int dust2 = Dust.NewDust(((Entity)target).position, 20, 20, 57, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}

	public override void AI()
	{
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura && ((ModProjectile)this).Projectile.frame < 5)
		{
			((ModProjectile)this).Projectile.frame = 5;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			for (int k = 0; k < 15; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 173, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 15; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 87, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}

	public override void PostAI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame == 5 && !player.GetThoriumPlayer().darkAura)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else if (((ModProjectile)this).Projectile.frame == 10)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
