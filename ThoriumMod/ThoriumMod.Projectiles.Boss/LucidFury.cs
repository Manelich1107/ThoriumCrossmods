using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class LucidFury : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 54;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * 0.9f;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(153, 180, false, false);
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<LucidNovaBoom>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
	}

	public override bool PreAI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 2f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		for (int num363 = 0; num363 < 3; num363++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 255, default(Color), 1.75f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft > 300 && ((ModProjectile)this).Projectile.timeLeft < 570)
		{
			float num367 = ((Entity)((ModProjectile)this).Projectile).position.X;
			float num368 = ((Entity)((ModProjectile)this).Projectile).position.Y;
			float num369 = 100000f;
			bool flag10 = false;
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 30f)
			{
				((ModProjectile)this).Projectile.ai[0] = 30f;
				for (int i = 0; i < 255; i++)
				{
					Player player = Main.player[i];
					if (((Entity)player).active && !player.dead)
					{
						float num371 = ((Entity)player).Center.X;
						float num372 = ((Entity)player).Center.Y;
						float num373 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num371) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num372);
						if (num373 < 800f && num373 < num369)
						{
							num369 = num373;
							num367 = num371;
							num368 = num372;
							flag10 = true;
						}
					}
				}
			}
			if (!flag10)
			{
				num367 = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) + ((Entity)((ModProjectile)this).Projectile).velocity.X * 100f;
				num368 = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) + ((Entity)((ModProjectile)this).Projectile).velocity.Y * 100f;
			}
			float num374 = 6f;
			float num375 = 0.065f;
			Vector2 vector27 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num376 = num367 - vector27.X;
			float num377 = num368 - vector27.Y;
			float num378 = (float)Math.Sqrt(num376 * num376 + num377 * num377);
			if (num378 > 0f)
			{
				num378 = num374 / num378;
			}
			num376 *= num378;
			num377 *= num378;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < num376)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num375;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && num376 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num375 * 2.5f;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.X > num376)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num375;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && num376 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num375 * 2.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num377)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num375;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && num377 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num375 * 2.5f;
					return false;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num377)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num375;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && num377 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num375 * 2.5f;
					return false;
				}
			}
		}
		else
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 1.005f;
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 173, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 1.5f).noGravity = true;
		}
		for (int i = 0; i < 10; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 27, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 2f).noGravity = true;
		}
	}
}
