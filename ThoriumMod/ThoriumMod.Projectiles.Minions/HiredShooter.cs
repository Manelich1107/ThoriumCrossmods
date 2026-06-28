using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class HiredShooter : Minion
{
	protected float idleAccel = 0.05f;

	protected float spacingMult = 1f;

	protected float viewDist = 1000f;

	protected float chaseDist = 250f;

	protected float chaseAccel = 5f;

	protected float inertia = 40f;

	protected int shootCool = 45;

	protected float shootSpeed;

	protected int shoot;

	public virtual void CreateDust()
	{
	}

	public virtual void SelectFrame()
	{
	}

	public override void Behavior()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.FixProjectileOverlap(spacingMult, idleAccel);
		Vector2 targetPos = ((Entity)((ModProjectile)this).Projectile).position;
		float targetDistSQ = viewDist * viewDist;
		bool target = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		for (int k = 0; k < Main.maxNPCs; k++)
		{
			NPC npc = Main.npc[k];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distanceSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distanceSQ < targetDistSQ && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
				{
					targetDistSQ = distanceSQ;
					targetPos = ((Entity)npc).Center;
					target = true;
				}
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > (target ? 1000000f : 250000f))
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		if (target && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Vector2 direction = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
			if (((Vector2)(ref direction)).Length() > chaseDist)
			{
				((Vector2)(ref direction)).Normalize();
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * inertia + direction * chaseAccel) / (inertia + 1f);
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * (float)Math.Pow(0.97, 40.0 / (double)inertia);
			}
		}
		else
		{
			if (!Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)player).Center, 1, 1))
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
			float speed = 6f;
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				speed = 15f;
			}
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 direction2 = ((Entity)player).Center - center;
			((ModProjectile)this).Projectile.netUpdate = true;
			int num = 1;
			for (int i = 0; i < ((Entity)((ModProjectile)this).Projectile).whoAmI; i++)
			{
				if (((Entity)Main.projectile[i]).active && Main.projectile[i].owner == ((ModProjectile)this).Projectile.owner && Main.projectile[i].type == ((ModProjectile)this).Projectile.type)
				{
					num++;
				}
			}
			direction2.X -= (10 + num * 40) * ((Entity)player).direction;
			direction2.Y -= 70f;
			float num2 = ((Vector2)(ref direction2)).Length();
			if (num2 > 200f && speed < 9f)
			{
				speed = 9f;
			}
			if (num2 < 100f && ((ModProjectile)this).Projectile.ai[0] == 1f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (num2 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			if (num2 > 48f)
			{
				((Vector2)(ref direction2)).Normalize();
				direction2 *= speed;
				float temp = inertia / 2f;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * temp + direction2) / (temp + 1f);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).direction = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * (float)Math.Pow(0.9, 40.0 / (double)inertia);
			}
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
		SelectFrame();
		CreateDust();
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -1);
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] != 0f || !target)
		{
			return;
		}
		if ((targetPos - ((Entity)((ModProjectile)this).Projectile).Center).X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -1);
		}
		else if ((targetPos - ((Entity)((ModProjectile)this).Projectile).Center).X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
		}
		if (((ModProjectile)this).Projectile.ai[1] >= (float)shootCool && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 shootVel = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
			if (shootVel == Vector2.Zero)
			{
				((Vector2)(ref shootVel))._002Ector(0f, 1f);
			}
			((Vector2)(ref shootVel)).Normalize();
			shootVel *= shootSpeed;
			int proj = Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, shootVel.X, shootVel.Y, shoot, (int)((StatModifier)(ref player.GetThoriumPlayer().hiredBoost)).ApplyTo(40f), ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
			Main.projectile[proj].timeLeft = 300;
			Main.projectile[proj].netUpdate = true;
			((ModProjectile)this).Projectile.netUpdate = true;
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = true;
		return true;
	}
}
