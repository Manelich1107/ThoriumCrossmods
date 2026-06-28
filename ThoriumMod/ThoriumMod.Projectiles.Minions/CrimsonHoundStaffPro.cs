using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class CrimsonHoundStaffPro : ModProjectile
{
	public const int stuckTimerMax = 180;

	public int stuckTimer;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 15;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(394);
		((Entity)((ModProjectile)this).Projectile).width = 58;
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
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Invalid comparison between Unknown and I4
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.localAI[0] >= 800f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (player.dead)
		{
			modPlayer.minionCrimsonHoundStaff = false;
		}
		if (modPlayer.minionCrimsonHoundStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		bool flag26 = true;
		Vector2 idleLocation = ((Entity)player).Center;
		if (flag26)
		{
			idleLocation.X -= (15 + ((Entity)player).width / 2) * ((Entity)player).direction;
			idleLocation.X -= ((ModProjectile)this).Projectile.minionPos * 40 * ((Entity)player).direction;
		}
		bool flag27 = true;
		int num656 = -1;
		float num657 = 450f;
		if (flag26)
		{
			num657 = 800f;
		}
		int num658 = 15;
		Vector2 val;
		if (((ModProjectile)this).Projectile.ai[0] == 0f && flag27)
		{
			NPC ownerMinionAttackTargetNPC4 = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
			if (ownerMinionAttackTargetNPC4 != null && ownerMinionAttackTargetNPC4.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
			{
				val = ((Entity)ownerMinionAttackTargetNPC4).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float num659 = ((Vector2)(ref val)).Length();
				if (num659 < num657)
				{
					num656 = ((Entity)ownerMinionAttackTargetNPC4).whoAmI;
					num657 = num659;
				}
			}
			if (num656 < 0)
			{
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC nPC3 = Main.npc[i];
					if (nPC3.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
					{
						val = ((Entity)nPC3).Center - ((Entity)((ModProjectile)this).Projectile).Center;
						float num661 = ((Vector2)(ref val)).Length();
						if (num661 < num657)
						{
							num656 = i;
							num657 = num661;
						}
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			float num662 = 0.2f;
			float num663 = 10f;
			int num664 = 200;
			if (num663 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
			{
				num663 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
			}
			Vector2 vector57 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float num665 = ((Vector2)(ref vector57)).Length();
			if (num665 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).position = ((Entity)player).Center - new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f;
			}
			if (num665 < (float)num664 && ((Entity)player).velocity.Y == 0f && ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height <= ((Entity)player).position.Y + (float)((Entity)player).height && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < -6f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -6f;
				}
			}
			if (num665 >= 60f)
			{
				((Vector2)(ref vector57)).Normalize();
				vector57 *= num663;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < vector57.X)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num662 * 1.5f;
					}
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > vector57.X)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num662 * 1.5f;
					}
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < vector57.Y)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num662;
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num662 * 1.5f;
					}
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > vector57.Y)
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
			if (flag26)
			{
				int num666 = ((ModProjectile)this).Projectile.frameCounter;
				((ModProjectile)this).Projectile.frameCounter = num666 + 1;
				if (((ModProjectile)this).Projectile.frameCounter > 3)
				{
					num666 = ((ModProjectile)this).Projectile.frame;
					((ModProjectile)this).Projectile.frame = num666 + 1;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				if ((((ModProjectile)this).Projectile.frame < 10) | (((ModProjectile)this).Projectile.frame > 13))
				{
					((ModProjectile)this).Projectile.frame = 10;
				}
				((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			((ModProjectile)this).Projectile.friendly = true;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = 0f;
			((ModProjectile)this).Projectile.frame = 4 + (int)((float)num658 - ((ModProjectile)this).Projectile.ai[1]) / (num658 / 3);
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
				((ModProjectile)this).Projectile.friendly = false;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (num656 >= 0)
		{
			float num667 = 400f;
			float num668 = 20f;
			if (flag26)
			{
				num667 = 700f;
			}
			if ((double)((Entity)((ModProjectile)this).Projectile).position.Y > Main.worldSurface * 16.0)
			{
				num667 *= 0.7f;
			}
			NPC nPC4 = Main.npc[num656];
			Vector2 center3 = ((Entity)nPC4).Center;
			val = center3 - ((Entity)((ModProjectile)this).Projectile).Center;
			float num669 = ((Vector2)(ref val)).Length();
			Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)nPC4).position, ((Entity)nPC4).width, ((Entity)nPC4).height);
			if (num669 < num667)
			{
				idleLocation = center3;
				if (center3.Y < ((Entity)((ModProjectile)this).Projectile).Center.Y - 30f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
				{
					float num670 = Math.Abs(center3.Y - ((Entity)((ModProjectile)this).Projectile).Center.Y);
					if (num670 < 120f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -10f;
					}
					else if (num670 < 210f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -13f;
					}
					else if (num670 < 270f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -15f;
					}
					else if (num670 < 310f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -17f;
					}
					else if (num670 < 380f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -18f;
					}
				}
			}
			if (num669 < num668)
			{
				((ModProjectile)this).Projectile.ai[0] = 2f;
				((ModProjectile)this).Projectile.ai[1] = num658;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f && num656 < 0)
		{
			float num671 = 500f;
			if (Main.player[((ModProjectile)this).Projectile.owner].rocketDelay2 > 0)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			Vector2 vector58 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			if (((Vector2)(ref vector58)).Length() > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).position = ((Entity)player).Center - new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f;
			}
			else if (((Vector2)(ref vector58)).Length() > num671 || Math.Abs(vector58.Y) > 300f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.netUpdate = true;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && vector58.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && vector58.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.tileCollide = true;
			float num672 = 0.5f;
			float num673 = 4f;
			float num674 = 4f;
			float num675 = 0.1f;
			if (num674 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
			{
				num674 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
				num672 = 0.7f;
			}
			int num676 = 0;
			bool flag28 = false;
			float num677 = idleLocation.X - ((Entity)((ModProjectile)this).Projectile).Center.X;
			if (Math.Abs(num677) > 5f)
			{
				if (num677 < 0f)
				{
					num676 = -1;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f - num673)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num672;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num675;
					}
				}
				else
				{
					num676 = 1;
					if (((Entity)((ModProjectile)this).Projectile).velocity.X < num673)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num672;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num675;
					}
				}
				if (!flag26)
				{
					flag28 = true;
				}
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
				if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) < num672 * 2f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
				}
			}
			if (num676 != 0)
			{
				int num678 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
				int num679 = (int)((Entity)((ModProjectile)this).Projectile).position.Y / 16;
				num678 += num676;
				num678 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
				for (int j = num679; j < num679 + ((Entity)((ModProjectile)this).Projectile).height / 16 + 1; j++)
				{
					if (WorldGen.SolidTile(num678, j, false))
					{
						flag28 = true;
					}
				}
			}
			Collision.StepUp(ref ((Entity)((ModProjectile)this).Projectile).position, ref ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ref ((ModProjectile)this).Projectile.stepSpeed, ref ((ModProjectile)this).Projectile.gfxOffY, 1, false, 0);
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f && flag28)
			{
				for (int k = 0; k < 3; k++)
				{
					int num681 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
					if (k == 0)
					{
						num681 = (int)((Entity)((ModProjectile)this).Projectile).position.X / 16;
					}
					if (k == 2)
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
						num681 += num676;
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
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num674)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = num674;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num674)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - num674;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num672 && num676 == 1)
			{
				((Entity)((ModProjectile)this).Projectile).direction = 1;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num672 && num676 == -1)
			{
				((Entity)((ModProjectile)this).Projectile).direction = -1;
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			if (flag26)
			{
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
						if (((ModProjectile)this).Projectile.frame >= 4)
						{
							((ModProjectile)this).Projectile.frame = 0;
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
					((ModProjectile)this).Projectile.frame = 14;
				}
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
			}
		}
		if (((ModProjectile)this).Projectile.HandleStuck(idleLocation.X, ref stuckTimer, 180))
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}
