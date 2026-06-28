using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class SpiritTrapperSpirit : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.9f, 0.5f, 0.95f);
		if (player.dead || !player.GetThoriumPlayer().setSpiritTrapper)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 10;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile other = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)other).active && other.owner == ((ModProjectile)this).Projectile.owner && other.type == ((ModProjectile)this).Projectile.type && Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X - ((Entity)other).position.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y - ((Entity)other).position.Y) < (float)((Entity)((ModProjectile)this).Projectile).width)
			{
				if (((Entity)((ModProjectile)this).Projectile).position.X < ((Entity)other).position.X)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - 0.05f;
				}
				else
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + 0.05f;
				}
				if (((Entity)((ModProjectile)this).Projectile).position.Y < ((Entity)other).position.Y)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - 0.05f;
				}
				else
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.05f;
				}
			}
		}
		float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		int num536 = 500;
		if (((ModProjectile)this).Projectile.ai[1] != 0f || ((ModProjectile)this).Projectile.friendly)
		{
			num536 = 1400;
		}
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)player).Center.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - ((Entity)player).Center.Y) > (float)num536)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		if (0 == 0)
		{
			((ModProjectile)this).Projectile.friendly = false;
			float num544 = 8f;
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				num544 = 12f;
			}
			Vector2 vector41 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num545 = ((Entity)player).Center.X - vector41.X;
			float num546 = ((Entity)player).Center.Y - vector41.Y - 60f;
			float num547 = (float)Math.Sqrt(num545 * num545 + num546 * num546);
			if (num547 < 100f && ((ModProjectile)this).Projectile.ai[0] == 1f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
			if (num547 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			if (num547 > 70f)
			{
				num547 = num544 / num547;
				num545 *= num547;
				num546 *= num547;
				((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num545) / 21f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num546) / 21f;
			}
			else
			{
				if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = -0.15f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.05f;
				}
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
			}
			((ModProjectile)this).Projectile.friendly = false;
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
			if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
			{
				((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] == -1f)
		{
			((ModProjectile)this).Projectile.ai[1] = 17f;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.friendly = false;
			float num548 = 8f;
			Vector2 vector42 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num549 = num533 - vector42.X;
			float num550 = num534 - vector42.Y;
			float num551 = (float)Math.Sqrt(num549 * num549 + num550 * num550);
			if (num551 < 100f)
			{
				num548 = 10f;
			}
			num551 = num548 / num551;
			num549 *= num551;
			num550 *= num551;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 14f + num549) / 15f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 14f + num550) / 15f;
		}
		else
		{
			((ModProjectile)this).Projectile.friendly = false;
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y) < 10f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 1.05f;
			}
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
		if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
		{
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 4)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
