using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class PillPopperPro2 : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.alpha = 150;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 90;
		fadeInTime = 2;
		fadeOutTime = 10;
		fadeOutSpeed = 25;
	}

	public override void AI()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float num = 50f;
		float num2 = 3f;
		float scaleFactor = 20f;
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
		Vector2 vector = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(num9 + ((num5 == -1) ? ((float)Math.PI) : 0f)) * 20f;
		Dust dust2 = Dust.NewDustDirect(vector - new Vector2(5f), 0, 0, 74, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 50, default(Color), 1.75f);
		dust2.velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(dust2.position) * 0.1f + dust2.velocity * 0.1f;
		dust2.noGravity = true;
		if (((ModProjectile)this).Projectile.ai[0] >= num - 8f && ((ModProjectile)this).Projectile.ai[0] < num - 2f)
		{
			for (int i = 0; i < 5; i++)
			{
				Dust obj = Dust.NewDustDirect(vector - new Vector2(5f), 0, 0, 74, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 50, default(Color), 1.25f);
				obj.velocity *= 1.2f;
				obj.noGravity = true;
				obj.scale += 0.15f;
			}
		}
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && target != player && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 3600f)
			{
				target.GetThoriumPlayer().SetLifeRecoveryEffect(LifeRecoveryEffectType.Generic, 300);
			}
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.975f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 10; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.5f);
			Main.dust[dust2].noGravity = true;
		}
	}
}
