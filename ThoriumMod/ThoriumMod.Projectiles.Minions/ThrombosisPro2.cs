using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class ThrombosisPro2 : ModProjectile
{
	public int currentTarget = -1;

	public bool attacked;

	public const int stuckTimerMax = 180;

	public int stuckTimer;

	public int frameIdle;

	public int frameJump = 1;

	public int frameWalkingStart;

	public int frameWalkingMax = 5;

	public int frameAttackStart = 6;

	public int frameAttackMax = 9;

	public int frameFlyingStart = 10;

	public int frameFlyingMax = 12;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 13;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(394);
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 0f;
		((ModProjectile)this).DrawOriginOffsetY = 4;
	}

	public override bool PreAI()
	{
		((ModProjectile)this).Projectile.damage = ((ModProjectile)this).Projectile.originalDamage;
		return true;
	}

	public override void AI()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef3: Invalid comparison between Unknown and I4
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_137d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_139d: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1403: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.localAI[0] >= 800f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		Vector2 idleLocation = ((Entity)player).Center;
		idleLocation.X -= (30 + ((Entity)player).width / 2) * ((Entity)player).direction;
		idleLocation.X -= ((ModProjectile)this).Projectile.minionPos * 40 * ((Entity)player).direction;
		int targetIndex = -1;
		float maxDistSQ = 640000f;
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
			if (tempTarget != null && !Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)tempTarget).Center, 1, 1) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)tempTarget).Center) > 22756f)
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
			if (((ModProjectile)this).Projectile.frame < frameFlyingStart)
			{
				((ModProjectile)this).Projectile.frame = frameFlyingStart;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (((ModProjectile)this).Projectile.frame > frameFlyingMax)
				{
					((ModProjectile)this).Projectile.frame = frameFlyingStart;
				}
			}
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = 0f;
			if (((ModProjectile)this).Projectile.frame < frameAttackStart)
			{
				((ModProjectile)this).Projectile.frame = frameAttackStart;
			}
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (((ModProjectile)this).Projectile.frame > frameAttackMax)
				{
					((ModProjectile)this).Projectile.frame = frameAttackStart;
				}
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
			float num666 = 700f;
			float num667 = 20f;
			if ((double)((Entity)((ModProjectile)this).Projectile).position.Y > Main.worldSurface * 16.0)
			{
				num666 *= 0.7f;
			}
			NPC nPC4 = Main.npc[targetIndex];
			currentTarget = targetIndex;
			Vector2 center3 = ((Entity)nPC4).Center;
			Vector2 val = center3 - ((Entity)((ModProjectile)this).Projectile).Center;
			float num668 = ((Vector2)(ref val)).Length();
			Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)nPC4).position, ((Entity)nPC4).width, ((Entity)nPC4).height);
			if (num668 < num666)
			{
				idleLocation = center3;
				if (center3.Y < ((Entity)((ModProjectile)this).Projectile).Center.Y - 30f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
				{
					float num669 = Math.Abs(center3.Y - ((Entity)((ModProjectile)this).Projectile).Center.Y);
					if (num669 < 120f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -8f;
					}
					else if (num669 < 210f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -11f;
					}
					else if (num669 < 270f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -13f;
					}
					else if (num669 < 310f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -15f;
					}
					else if (num669 < 380f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -16f;
					}
				}
			}
			if (num668 < num667 + 100f)
			{
				((ModProjectile)this).Projectile.ai[0] = 2f;
				((ModProjectile)this).Projectile.ai[1] = 20f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f && targetIndex < 0)
		{
			float num670 = 500f;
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
			else if (distToPlayerSQ > num670 * num670 || Math.Abs(toPlayer2.Y) > 90000f)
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
			float num671 = 0.5f;
			float num672 = 4f;
			float num673 = 4f;
			float num674 = 0.15f;
			if (num673 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
			{
				num673 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
				num671 = 0.7f;
			}
			int num675 = 0;
			bool flag28 = false;
			float num676 = idleLocation.X - ((Entity)((ModProjectile)this).Projectile).Center.X;
			if (Math.Abs(num676) > 5f)
			{
				if (num676 < 0f)
				{
					num675 = -1;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f - num672)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num671;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num674;
					}
				}
				else
				{
					num675 = 1;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X < num672)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num671;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num674;
					}
				}
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
				if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) < num671 * 2f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
				}
			}
			if (num675 != 0)
			{
				int num677 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
				int num678 = (int)((Entity)((ModProjectile)this).Projectile).position.Y / 16;
				num677 += num675;
				num677 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
				for (int k = num678; k < num678 + ((Entity)((ModProjectile)this).Projectile).height / 16 + 1; k++)
				{
					if (WorldGen.SolidTile(num677, k, false))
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
						num681 += num675;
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
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num673)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = num673;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num673)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - num673;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num671 && num675 == 1)
			{
				((Entity)((ModProjectile)this).Projectile).direction = 1;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num671 && num675 == -1)
			{
				((Entity)((ModProjectile)this).Projectile).direction = -1;
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = 0f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
			{
				if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
				{
					((ModProjectile)this).Projectile.frame = frameIdle;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				else if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) >= 0.5f)
				{
					Projectile projectile5 = ((ModProjectile)this).Projectile;
					projectile5.frameCounter += (int)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X);
					if (((ModProjectile)this).Projectile.frameCounter > 10)
					{
						Projectile projectile6 = ((ModProjectile)this).Projectile;
						projectile6.frame++;
						((ModProjectile)this).Projectile.frameCounter = 0;
					}
					if (((ModProjectile)this).Projectile.frame > frameWalkingMax)
					{
						((ModProjectile)this).Projectile.frame = frameWalkingStart;
					}
				}
				else
				{
					((ModProjectile)this).Projectile.frame = frameIdle;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				((ModProjectile)this).Projectile.frame = frameJump;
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
			if (((ModProjectile)this).Projectile.ai[0] != 1f && ((Entity)target).whoAmI > -1 && ((Entity)target).active && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 22500f)
			{
				((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).Center.X < ((Entity)target).Center.X) ? 1 : (-1));
				if (((ModProjectile)this).Projectile.frame == frameAttackStart + 1 && !attacked)
				{
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<ThrombosisPro3>(), ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f);
					}
					attacked = true;
					((ModProjectile)this).Projectile.ai[1] = 10f;
				}
			}
		}
		if (((ModProjectile)this).Projectile.frame != frameAttackStart + 1)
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
				if (toTarget.Y > 4f && Math.Abs(toTarget.X) < 300f)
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

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 20; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 5, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 50, default(Color), 2f).noGravity = true;
		}
	}
}
