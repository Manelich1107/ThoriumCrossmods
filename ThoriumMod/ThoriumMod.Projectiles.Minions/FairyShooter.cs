using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class FairyShooter : Minion
{
	protected float idleAccel = 0.1f;

	protected float spacingMult = 1f;

	protected float viewDist = 1000f;

	protected float chaseDist = 50f;

	protected float chaseAccel = 8f;

	protected float inertia = 40f;

	protected int shootCool = 20;

	protected int shootDistance;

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
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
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
				targetPos = ((Entity)npc).Center;
				target = true;
			}
		}
		else
		{
			for (int k = 0; k < Main.maxNPCs; k++)
			{
				NPC npc2 = Main.npc[k];
				if (npc2.CanBeChasedBy((object)this, false))
				{
					float distanceSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc2).Center);
					if (distanceSQ < targetDistSQ && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc2).position, ((Entity)npc2).width, ((Entity)npc2).height))
					{
						targetDistSQ = distanceSQ;
						targetPos = ((Entity)npc2).Center;
						target = true;
					}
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
		if (((ModProjectile)this).Projectile.ai[1] >= (float)shootCool && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPos) < (float)(shootDistance * shootDistance) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 shootVel = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
			if (shootVel == Vector2.Zero)
			{
				((Vector2)(ref shootVel))._002Ector(0f, 1f);
			}
			((Vector2)(ref shootVel)).Normalize();
			shootVel *= shootSpeed;
			int proj = Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, shootVel.X, shootVel.Y, shoot, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
			Main.projectile[proj].timeLeft = 30;
			Main.projectile[proj].netUpdate = true;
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
