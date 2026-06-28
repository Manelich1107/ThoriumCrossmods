using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class NightStaffPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 5;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		SoundEngine.PlaySound(ref SoundID.Item9, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		float spread = 0.25f;
		float baseSpeed = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		double num = Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y);
		double randomAngle = num + (double)(0.35f * spread);
		double randomAngle2 = num;
		double randomAngle3 = num - (double)(0.35f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		IEntitySource source_OnHit = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		int type = ModContent.ProjectileType<NightStaffPro2>();
		int damage1 = (int)((double)((ModProjectile)this).Projectile.damage * 0.5);
		float knockBack = ((ModProjectile)this).Projectile.knockBack * 0.5f;
		Projectile.NewProjectile(source_OnHit, ((Entity)player).Center.X, ((Entity)player).Center.Y - 10f, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle), type, damage1, knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile(source_OnHit, ((Entity)player).Center.X, ((Entity)player).Center.Y - 10f, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle3), type, damage1, knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile(source_OnHit, ((Entity)player).Center.X, ((Entity)player).Center.Y - 10f, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle2), type, damage1, knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 0, default(Color), 2f);
		Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X;
		Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		Dust obj = Main.dust[num366];
		obj.velocity *= 0f;
		Main.dust[num366].noGravity = true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 2f);
			Main.dust[dust].noGravity = true;
		}
	}
}
