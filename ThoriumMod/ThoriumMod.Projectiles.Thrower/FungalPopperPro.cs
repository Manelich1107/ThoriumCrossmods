using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Thrower;

public class FungalPopperPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<FungalGrowth>(), 180, false);
		float spread = 0.25f;
		float baseSpeed = (float)Math.Sqrt(((Entity)((ModProjectile)this).Projectile).velocity.X * ((Entity)((ModProjectile)this).Projectile).velocity.X + ((Entity)((ModProjectile)this).Projectile).velocity.Y * ((Entity)((ModProjectile)this).Projectile).velocity.Y);
		double num = Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y);
		double randomAngle = num + (double)(0.25f * spread);
		double randomAngle2 = num;
		double randomAngle3 = num - (double)(0.25f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		IEntitySource source_OnHit = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		int type = ModContent.ProjectileType<FungalPopperPro2>();
		int dmg = (int)((float)((ModProjectile)this).Projectile.damage * 0.5f);
		float kb = 2f;
		Projectile.NewProjectile(source_OnHit, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle), type, dmg, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		Projectile.NewProjectile(source_OnHit, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle3), type, dmg, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		Projectile.NewProjectile(source_OnHit, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle2), type, dmg, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 132, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}
}
