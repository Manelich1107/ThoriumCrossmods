using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles.Healer;

public class BloomingWandPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float num = 50f;
		float num2 = 3f;
		float scaleFactor = 20f;
		_ = Vector2.Zero;
		_ = ((ModProjectile)this).Projectile.damage;
		int num5 = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		_ = ((ModProjectile)this).Projectile.ai[0] / num;
		float num7 = 1f;
		((ModProjectile)this).Projectile.ai[0] += num7;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)Math.PI * 2f * num2 / num * (float)num5;
		_ = ((ModProjectile)this).Projectile.ai[0];
		_ = num / 2f;
		float num9 = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)num5;
		_ = Utils.ToRotationVector2(num9 + ((num5 == -1) ? ((float)Math.PI) : 0f)) * (((ModProjectile)this).Projectile.ai[0] / num) * scaleFactor;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(num9 + ((num5 == -1) ? ((float)Math.PI) : 0f)) * 24f;
		Dust dust2 = Dust.NewDustDirect(val - new Vector2(5f), 0, 0, ModContent.DustType<PollenDust>(), ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 50, default(Color), 1.25f);
		dust2.velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(dust2.position) * 0.1f + dust2.velocity * 0.1f;
		dust2.noGravity = true;
		Dust dust3 = Dust.NewDustDirect(val - new Vector2(5f), 0, 0, 89, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 0, default(Color), 1f);
		dust3.velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(dust3.position) * 0.1f + dust3.velocity * 0.1f;
		dust3.noGravity = true;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity / 1.01f;
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && target != player && ((ModProjectile)this).Projectile.penetrate != 1 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 1600f)
			{
				HealOverTimePro.SpawnOrRefresh<BloomingWandPro2>(player, target, 280);
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.penetrate--;
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 89, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}
}
