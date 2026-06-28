using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class MaliciousFaceShooter : Minion
{
	protected float idleAccel = 0.05f;

	protected float spacingMult = 1f;

	protected float viewDist = 1000f;

	protected float chaseDist = 150f;

	protected float chaseAccel = 7.5f;

	protected float inertia = 20f;

	protected int laserCharge;

	protected int laserPause;

	protected float shootSpeed;

	protected int shootCooldown;

	protected int shootProjectile;

	protected int shootProjectile2;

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
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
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
				if (npc2.CanBeChasedBy((object)null, false))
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
			Vector2 direction = targetPos - new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f);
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
			if (num2 > 75f)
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
		if (((ModProjectile)this).Projectile.ai[0] == 0f && target)
		{
			if ((targetPos - ((Entity)((ModProjectile)this).Projectile).Center).X > 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -1);
			}
			else if ((targetPos - ((Entity)((ModProjectile)this).Projectile).Center).X < 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
			}
			if (laserCharge < 3)
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
				int shootCycleCool = shootCooldown * 7;
				if (((ModProjectile)this).Projectile.ai[1] % (float)shootCooldown == 0f && ((ModProjectile)this).Projectile.ai[1] > (float)shootCycleCool)
				{
					if (((ModProjectile)this).Projectile.ai[1] >= (float)(shootCycleCool + shootCooldown * 5))
					{
						laserCharge++;
						((ModProjectile)this).Projectile.ai[1] = 0f;
					}
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
						Vector2 shootVel = targetPos - new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f);
						if (shootVel == Vector2.Zero)
						{
							((Vector2)(ref shootVel))._002Ector(0f, 1f);
						}
						((Vector2)(ref shootVel)).Normalize();
						shootVel *= shootSpeed;
						int proj = Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f, shootVel.X, shootVel.Y, shootProjectile, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
						Main.projectile[proj].timeLeft = 300;
						Main.projectile[proj].netUpdate = true;
						((ModProjectile)this).Projectile.netUpdate = true;
					}
				}
			}
			else
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
				if (((ModProjectile)this).Projectile.ai[1] > 0f)
				{
					Vector2 offset = default(Vector2);
					for (int j = 0; j < 1; j++)
					{
						((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
						Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - 10f, ((Entity)((ModProjectile)this).Projectile).Center.Y + 2f) + offset, 20, 20, 90, 0f, 0f, 0, default(Color), 1.15f);
						obj.noGravity = true;
						obj.velocity = -offset * 0.075f;
					}
				}
				int shootCycleCool2 = shootCooldown * 7;
				if (((ModProjectile)this).Projectile.ai[1] > (float)(shootCycleCool2 + shootCooldown * 5))
				{
					((ModProjectile)this).Projectile.ai[1] = 0f;
					laserPause = 60;
					laserCharge = 0;
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						Vector2 shootVel2 = targetPos - new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f);
						if (shootVel2 == Vector2.Zero)
						{
							((Vector2)(ref shootVel2))._002Ector(0f, 1f);
						}
						((Vector2)(ref shootVel2)).Normalize();
						shootVel2 *= shootSpeed * 0.4f;
						ShootSecond(shootVel2);
						((ModProjectile)this).Projectile.netUpdate = true;
					}
				}
			}
		}
		if (laserPause > 0)
		{
			laserPause--;
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		}
	}

	public virtual void ShootSecond(Vector2 shootVel)
	{
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = true;
		return true;
	}
}
