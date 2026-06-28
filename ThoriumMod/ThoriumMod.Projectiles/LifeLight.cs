using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class LifeLight : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.extraUpdates = 3;
		((ModProjectile)this).Projectile.alpha = 255;
		fadeInSpeed = 50;
		forwardRotation = true;
		rotationOffset = -(float)Math.PI / 2f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] < 5f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
			}
			return false;
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Main.player[((ModProjectile)this).Projectile.owner].HealLife(1);
	}

	public override void AI()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 100)
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		if (((ModProjectile)this).Projectile.alpha <= 0)
		{
			((ModProjectile)this).Projectile.extraUpdates = 0;
		}
		for (int num363 = 0; num363 < 3; num363++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
			Main.dust[num366].scale = 0.5f;
		}
		float num367 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num368 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		float num369 = 100000f;
		bool flag10 = false;
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] > 30f)
		{
			((ModProjectile)this).Projectile.ai[0] = 30f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && !((Entity)Main.npc[i]).wet)
				{
					float num371 = ((Entity)Main.npc[i]).position.X + (float)(((Entity)Main.npc[i]).width / 2);
					float num372 = ((Entity)Main.npc[i]).position.Y + (float)(((Entity)Main.npc[i]).height / 2);
					float num373 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num371) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num372);
					if (num373 < 800f && num373 < num369 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)Main.npc[i]).position, ((Entity)Main.npc[i]).width, ((Entity)Main.npc[i]).height))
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
		else
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		float num374 = 6f;
		float num375 = 0.1f;
		num374 = 9f;
		num375 = 0.2f;
		Vector2 vector27 = default(Vector2);
		((Vector2)(ref vector27))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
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
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num375 * 2f;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X > num376)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num375;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && num376 < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num375 * 2f;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num377)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num375;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && num377 > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num375 * 2f;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num377)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num375;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && num377 < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num375 * 2f;
			}
		}
	}
}
