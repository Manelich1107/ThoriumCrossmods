using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class YarnBallPro : ModProjectile
{
	public int currentTarget = -1;

	public bool attacked;

	public const int stuckTimerMax = 180;

	public int stuckTimer;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 14;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(394);
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
	}

	public override void AI()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1003: Invalid comparison between Unknown and I4
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1013: Unknown result type (might be due to invalid IL or missing references)
		//IL_1018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_104d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_149d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1514: Unknown result type (might be due to invalid IL or missing references)
		//IL_1519: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.localAI[0] >= 800f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (player.dead)
		{
			modPlayer.minionYarnBall = false;
		}
		if (modPlayer.minionYarnBall)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		Vector2 idleLocation = ((Entity)player).Center;
		idleLocation.X -= (30 + ((Entity)player).width / 2) * ((Entity)player).direction;
		idleLocation.X -= ((ModProjectile)this).Projectile.minionPos * 40 * ((Entity)player).direction;
		int targetIndex = -1;
		float maxDistSQ = 640000f;
		int num658 = 10;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			NPC targetNPC = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
			if (targetNPC != null && targetNPC.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)targetNPC).Center);
				if (distSQ < maxDistSQ)
				{
					targetIndex = ((Entity)targetNPC).whoAmI;
					maxDistSQ = distSQ;
				}
			}
			if (targetIndex < 0)
			{
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc.CanBeChasedBy((object)null, false))
					{
						float distSQ2 = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
						if (distSQ2 < maxDistSQ)
						{
							targetIndex = i;
							maxDistSQ = distSQ2;
						}
					}
				}
			}
		}
		if (targetIndex != -1)
		{
			NPC tempTarget = Main.npc[targetIndex];
			if (tempTarget != null && !Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)tempTarget).Center, 1, 1) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)tempTarget).Center) > 14656f)
			{
				int tempTargetIndex = -1;
				maxDistSQ = 640000f;
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					NPC npc2 = Main.npc[j];
					if (npc2.CanBeChasedBy((object)null, false) && ((Entity)npc2).whoAmI != targetIndex)
					{
						float distSQ3 = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc2).Center);
						if (distSQ3 < maxDistSQ && (Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc2).Center, 1, 1) || Collision.CanHitLine(((Entity)player).Center, 1, 1, ((Entity)npc2).Center, 1, 1)))
						{
							tempTargetIndex = j;
							maxDistSQ = distSQ3;
						}
					}
				}
				if (tempTargetIndex != -1)
				{
					targetIndex = tempTargetIndex;
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			float num662 = 0.3f;
			float num663 = 10f;
			int num664 = 200;
			if (num663 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
			{
				num663 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
			}
			Vector2 toPlayer = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float num665 = ((Vector2)(ref toPlayer)).LengthSquared();
			if (num665 > 2250000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			if (num665 < (float)(num664 * num664) && ((Entity)player).velocity.Y == 0f && ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height <= ((Entity)player).position.Y + (float)((Entity)player).height && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < -6f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -6f;
				}
			}
			if (num665 >= 3600f)
			{
				((Vector2)(ref toPlayer)).Normalize();
				toPlayer *= num663;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < toPlayer.X)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num662 * 1.5f;
					}
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > toPlayer.X)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num662 * 1.5f;
					}
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < toPlayer.Y)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num662 * 1.5f;
					}
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > toPlayer.Y)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num662 * 1.5f;
					}
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
			}
			int num666 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 4f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - 4f) - ((Entity)((ModProjectile)this).Projectile).velocity, 8, 8, 16, (0f - ((Entity)((ModProjectile)this).Projectile).velocity.X) * 0.5f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.5f, 50, default(Color), 1.7f);
			Main.dust[num666].velocity.X = Main.dust[num666].velocity.X * 0.2f;
			Main.dust[num666].velocity.Y = Main.dust[num666].velocity.Y * 0.2f;
			Main.dust[num666].noGravity = true;
			int num667 = ((ModProjectile)this).Projectile.frameCounter;
			((ModProjectile)this).Projectile.frameCounter = num667 + 1;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				num667 = ((ModProjectile)this).Projectile.frame;
				((ModProjectile)this).Projectile.frame = num667 + 1;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if ((((ModProjectile)this).Projectile.frame < 11) | (((ModProjectile)this).Projectile.frame > 13))
			{
				((ModProjectile)this).Projectile.frame = 11;
			}
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = 0f;
			((ModProjectile)this).Projectile.frame = 6 + (int)((float)num658 - ((ModProjectile)this).Projectile.ai[1]) / (num658 / 3);
			if (((ModProjectile)this).Projectile.frame > 10)
			{
				((ModProjectile)this).Projectile.frame = 6;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.frame += 3;
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
			}
			((ModProjectile)this).Projectile.ai[1] -= 1f;
			if (((ModProjectile)this).Projectile.ai[1] <= 0f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (targetIndex >= 0)
		{
			float num668 = 700f;
			float num669 = 20f;
			if ((double)((Entity)((ModProjectile)this).Projectile).position.Y > Main.worldSurface * 16.0)
			{
				num668 *= 0.7f;
			}
			NPC nPC4 = Main.npc[targetIndex];
			currentTarget = targetIndex;
			Vector2 center3 = ((Entity)nPC4).Center;
			Vector2 val = center3 - ((Entity)((ModProjectile)this).Projectile).Center;
			float num670 = ((Vector2)(ref val)).Length();
			Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)nPC4).position, ((Entity)nPC4).width, ((Entity)nPC4).height);
			if (num670 < num668)
			{
				idleLocation = center3;
				if (center3.Y < ((Entity)((ModProjectile)this).Projectile).Center.Y - 30f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
				{
					float num671 = Math.Abs(center3.Y - ((Entity)((ModProjectile)this).Projectile).Center.Y);
					if (num671 < 120f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -8f;
					}
					else if (num671 < 210f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -11f;
					}
					else if (num671 < 270f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -13f;
					}
					else if (num671 < 310f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -15f;
					}
					else if (num671 < 380f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -16f;
					}
				}
			}
			if (num670 < num669 + 100f)
			{
				((ModProjectile)this).Projectile.ai[0] = 2f;
				((ModProjectile)this).Projectile.ai[1] = num658;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f && targetIndex < 0)
		{
			float num672 = 500f;
			if (Main.player[((ModProjectile)this).Projectile.owner].rocketDelay2 > 0)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			Vector2 toPlayer2 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float distToPlayerSQ = ((Vector2)(ref toPlayer2)).LengthSquared();
			if (distToPlayerSQ > 2250000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			else if (distToPlayerSQ > num672 * num672 || Math.Abs(toPlayer2.Y) > 90000f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.netUpdate = true;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && toPlayer2.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && toPlayer2.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.tileCollide = true;
			float num673 = 0.5f;
			float num674 = 3f;
			float num675 = 3f;
			float num676 = 0.1f;
			if (num675 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
			{
				num675 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
				num673 = 0.7f;
			}
			int num677 = 0;
			bool flag28 = false;
			float num678 = idleLocation.X - ((Entity)((ModProjectile)this).Projectile).Center.X;
			if (Math.Abs(num678) > 5f)
			{
				if (num678 < 0f)
				{
					num677 = -1;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f - num674)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num673;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num676;
					}
				}
				else
				{
					num677 = 1;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X < num674)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num673;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num676;
					}
				}
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
				if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) < num673 * 2f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
				}
			}
			if (num677 != 0)
			{
				int num679 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
				int num680 = (int)((Entity)((ModProjectile)this).Projectile).position.Y / 16;
				num679 += num677;
				num679 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
				for (int k = num680; k < num680 + ((Entity)((ModProjectile)this).Projectile).height / 16 + 1; k++)
				{
					if (WorldGen.SolidTile(num679, k, false))
					{
						flag28 = true;
					}
				}
			}
			Collision.StepUp(ref ((Entity)((ModProjectile)this).Projectile).position, ref ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ref ((ModProjectile)this).Projectile.stepSpeed, ref ((ModProjectile)this).Projectile.gfxOffY, 1, false, 0);
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f && flag28)
			{
				for (int l = 0; l < 3; l++)
				{
					int num681 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
					if (l == 0)
					{
						num681 = (int)((Entity)((ModProjectile)this).Projectile).position.X / 16;
					}
					if (l == 2)
					{
						num681 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width) / 16;
					}
					int num682 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height) / 16;
					if (!WorldGen.SolidTile(num681, num682, false))
					{
						Tile val2 = ((Tilemap)(ref Main.tile))[num681, num682];
						if (!((Tile)(ref val2)).IsHalfBlock)
						{
							val2 = ((Tilemap)(ref Main.tile))[num681, num682];
							if ((int)((Tile)(ref val2)).Slope <= 0)
							{
								bool[] platforms = Sets.Platforms;
								val2 = ((Tilemap)(ref Main.tile))[num681, num682];
								if (!platforms[((Tile)(ref val2)).TileType])
								{
									continue;
								}
								val2 = ((Tilemap)(ref Main.tile))[num681, num682];
								if (!((Tile)(ref val2)).HasTile)
								{
									continue;
								}
								val2 = ((Tilemap)(ref Main.tile))[num681, num682];
								if (((Tile)(ref val2)).IsActuated)
								{
									continue;
								}
							}
						}
					}
					try
					{
						num681 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
						num682 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) / 16;
						num681 += num677;
						num681 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
						if (!WorldGen.SolidTile(num681, num682 - 1, false) && !WorldGen.SolidTile(num681, num682 - 2, false))
						{
							((Entity)((ModProjectile)this).Projectile).velocity.Y = -5.1f;
						}
						else if (!WorldGen.SolidTile(num681, num682 - 2, false))
						{
							((Entity)((ModProjectile)this).Projectile).velocity.Y = -7.1f;
						}
						else if (WorldGen.SolidTile(num681, num682 - 5, false))
						{
							((Entity)((ModProjectile)this).Projectile).velocity.Y = -11.1f;
						}
						else if (WorldGen.SolidTile(num681, num682 - 4, false))
						{
							((Entity)((ModProjectile)this).Projectile).velocity.Y = -10.1f;
						}
						else
						{
							((Entity)((ModProjectile)this).Projectile).velocity.Y = -9.1f;
						}
					}
					catch
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -9.1f;
					}
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num675)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = num675;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num675)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - num675;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num673 && num677 == 1)
			{
				((Entity)((ModProjectile)this).Projectile).direction = 1;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num673 && num677 == -1)
			{
				((Entity)((ModProjectile)this).Projectile).direction = -1;
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = 0f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
			{
				if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
				{
					((ModProjectile)this).Projectile.frame = 0;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				else if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) >= 0.5f)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					projectile2.frameCounter += (int)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X);
					int num683 = ((ModProjectile)this).Projectile.frameCounter;
					((ModProjectile)this).Projectile.frameCounter = num683 + 1;
					if (((ModProjectile)this).Projectile.frameCounter > 10)
					{
						num683 = ((ModProjectile)this).Projectile.frame;
						((ModProjectile)this).Projectile.frame = num683 + 1;
						((ModProjectile)this).Projectile.frameCounter = 0;
					}
					if (((ModProjectile)this).Projectile.frame >= 6)
					{
						((ModProjectile)this).Projectile.frame = 1;
					}
				}
				else
				{
					((ModProjectile)this).Projectile.frame = 0;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				((ModProjectile)this).Projectile.frame = 11;
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
			}
		}
		if (currentTarget != -1)
		{
			NPC target = Main.npc[currentTarget];
			if (((ModProjectile)this).Projectile.ai[0] != 1f && ((Entity)target).whoAmI > -1 && ((Entity)target).active && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 14400f)
			{
				((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).Center.X < ((Entity)target).Center.X) ? 1 : (-1));
				if (((ModProjectile)this).Projectile.frame == 6 && !attacked)
				{
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<YarnBallProShoot>(), ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f);
					}
					attacked = true;
				}
			}
		}
		if (((ModProjectile)this).Projectile.frame != 6)
		{
			attacked = false;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
		}
		if (((ModProjectile)this).Projectile.HandleStuck(idleLocation.X, ref stuckTimer, 180))
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 1f && currentTarget > -1)
		{
			NPC target = Main.npc[currentTarget];
			if (target != null && ((Entity)target).active)
			{
				Vector2 toTarget = ((Entity)target).Bottom - ((Entity)((ModProjectile)this).Projectile).Bottom;
				if (toTarget.Y > 0f && Math.Abs(toTarget.X) < 300f)
				{
					fallThrough = true;
				}
				else
				{
					fallThrough = false;
				}
				goto IL_0078;
			}
		}
		fallThrough = false;
		goto IL_0078;
		IL_0078:
		return ((ModProjectile)this).TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
	}
}
