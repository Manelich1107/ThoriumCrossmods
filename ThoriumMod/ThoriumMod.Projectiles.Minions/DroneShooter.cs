using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class DroneShooter : Minion
{
	protected float idleAccel = 0.05f;

	protected float spacingMult = 1.15f;

	protected float viewDist = 1000f;

	protected float chaseDist = 325f;

	protected float chaseAccel = 6f;

	protected float inertia = 40f;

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
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.FixProjectileOverlap(spacingMult, idleAccel);
		Vector2 targetPos = ((Entity)((ModProjectile)this).Projectile).position;
		float targetDistSQ = viewDist * viewDist;
		bool target = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		if (player.HasMinionAttackTargetNPC)
		{
			NPC npc = Main.npc[player.MinionAttackTargetNPC];
			if (Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
			{
				targetPos.Y = ((Entity)npc).Center.Y - (float)Math.Min(18, ((Entity)npc).height / 3);
				targetPos.X = ((Entity)npc).Center.X;
				target = true;
			}
		}
		else
		{
			for (int k = 0; k < Main.maxNPCs; k++)
			{
				NPC npc2 = Main.npc[k];
				if (npc2.CanBeChasedBy((object)null, false))
				{
					float distanceSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc2).Center);
					if (distanceSQ < targetDistSQ && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc2).position, ((Entity)npc2).width, ((Entity)npc2).height))
					{
						targetDistSQ = distanceSQ;
						targetPos.Y = ((Entity)npc2).Center.Y - (float)Math.Min(18, ((Entity)npc2).height / 3);
						targetPos.X = ((Entity)npc2).Center.X;
						target = true;
					}
				}
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > (target ? 2250000f : 250000f))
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
		if (((ModProjectile)this).Projectile.ai[1] >= 10f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 shootPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2((float)(-((ModProjectile)this).Projectile.spriteDirection), 18f);
			Vector2 shootVel = targetPos - shootPos;
			if (shootVel == Vector2.Zero)
			{
				shootVel = Vector2.UnitY;
			}
			((Vector2)(ref shootVel)).Normalize();
			shootVel *= shootSpeed;
			Projectile.NewProjectile(source_FromThis, shootPos, shootVel, shoot, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
			((ModProjectile)this).Projectile.ai[1] = 0f;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = true;
		return true;
	}
}
