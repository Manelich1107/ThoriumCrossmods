using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class NebulaReflectionPro : ModProjectile
{
	private int summonShootCD = 60;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 18;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.minionSlots = 2f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).DrawOffsetX = -38 + ((Entity)((ModProjectile)this).Projectile).width / 2;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override void AI()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1006: Unknown result type (might be due to invalid IL or missing references)
		//IL_101c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_118c: Unknown result type (might be due to invalid IL or missing references)
		//IL_113a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dae: Unknown result type (might be due to invalid IL or missing references)
		//IL_120a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1220: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fe: Invalid comparison between Unknown and I4
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionNebulaReflection = false;
		}
		if (modPlayer.minionNebulaReflection)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 360000f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).position.X;
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).position.Y;
		}
		if (!((Entity)player).active)
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
			return;
		}
		if (summonShootCD > 0)
		{
			summonShootCD--;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		int directionNumber = 1;
		if (((Entity)((ModProjectile)this).Projectile).lavaWet)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		int num = 10;
		int num2 = 40 * (((ModProjectile)this).Projectile.minionPos + 1) * ((Entity)player).direction;
		if (((Entity)player).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X - (float)num + (float)num2)
		{
			flag = true;
		}
		else if (((Entity)player).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X + (float)num + (float)num2)
		{
			flag2 = true;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			int num37 = 500;
			num37 += 40 * ((ModProjectile)this).Projectile.minionPos;
			if (((ModProjectile)this).Projectile.localAI[0] > 0f)
			{
				num37 += 500;
			}
			if (player.rocketDelay2 > 0)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
			Vector2 vector6 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num38 = ((Entity)player).Center.X - vector6.X;
			float num39 = ((Entity)player).Center.Y - vector6.Y;
			if ((float)Math.Sqrt(num38 * num38 + num39 * num39) > (float)num37 || (Math.Abs(num39) > 300f && ((ModProjectile)this).Projectile.localAI[0] <= 0f))
			{
				if (num39 > 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
				if (num39 < 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			float num41 = 0.5f;
			int num42 = 100;
			((ModProjectile)this).Projectile.tileCollide = false;
			Vector2 vector7 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num43 = ((Entity)player).Center.X - vector7.X;
			num43 -= (float)(40 * ((Entity)player).direction);
			float num44 = 800f;
			bool flag6 = false;
			int num45 = -1;
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				if (!Main.npc[j].CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
				{
					continue;
				}
				float num46 = ((Entity)Main.npc[j]).position.X + (float)(((Entity)Main.npc[j]).width / 2);
				float num47 = ((Entity)Main.npc[j]).position.Y + (float)(((Entity)Main.npc[j]).height / 2);
				if (Math.Abs(((Entity)player).Center.X - num46) + Math.Abs(((Entity)player).Center.Y - num47) < num44)
				{
					if (Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)Main.npc[j]).position, ((Entity)Main.npc[j]).width, ((Entity)Main.npc[j]).height))
					{
						num45 = j;
					}
					flag6 = true;
					break;
				}
			}
			if (!flag6)
			{
				num43 -= (float)(40 * ((ModProjectile)this).Projectile.minionPos * ((Entity)player).direction);
			}
			if (flag6 && num45 >= 0)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
			float num49 = ((Entity)player).Center.Y - vector7.Y;
			float num50 = (float)Math.Sqrt(num43 * num43 + num49 * num49);
			float num51 = 10f;
			num41 = 0.4f;
			num51 = 12f;
			if (num51 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
			{
				num51 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
			}
			if (num50 < (float)num42 && ((Entity)player).velocity.Y == 0f && ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height <= ((Entity)player).position.Y + (float)((Entity)player).height && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < -6f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -6f;
				}
			}
			if (num50 < 60f)
			{
				num43 = ((Entity)((ModProjectile)this).Projectile).velocity.X;
				num49 = ((Entity)((ModProjectile)this).Projectile).velocity.Y;
			}
			else
			{
				num50 = num51 / num50;
				num43 *= num50;
				num49 *= num50;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < num43)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num41 * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num43)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num41 * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num49)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num41 * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num49)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num41 * 1.5f;
				}
			}
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X > 0.5)
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
			else if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < -0.5)
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
			((ModProjectile)this).Projectile.rotation = 0f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 6)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame > 17)
			{
				((ModProjectile)this).Projectile.frame = 12;
			}
			return;
		}
		float num58 = 40 * ((ModProjectile)this).Projectile.minionPos;
		int num59 = 30;
		int num60 = 60;
		((ModProjectile)this).Projectile.localAI[0] -= 1f;
		if (((ModProjectile)this).Projectile.localAI[0] < 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		else
		{
			float num61 = ((Entity)((ModProjectile)this).Projectile).position.X;
			float num62 = ((Entity)((ModProjectile)this).Projectile).position.Y;
			float num63 = 100000f;
			float num64 = num63;
			int num65 = -1;
			NPC ownerMinionAttackTargetNPC = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
			if (ownerMinionAttackTargetNPC != null && ownerMinionAttackTargetNPC.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
			{
				float num66 = ((Entity)ownerMinionAttackTargetNPC).position.X + (float)(((Entity)ownerMinionAttackTargetNPC).width / 2);
				float num67 = ((Entity)ownerMinionAttackTargetNPC).position.Y + (float)(((Entity)ownerMinionAttackTargetNPC).height / 2);
				float num68 = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - num66) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - num67);
				if (num68 < num63)
				{
					if (num65 == -1 && num68 <= num64)
					{
						num64 = num68;
						num61 = num66;
						num62 = num67;
					}
					if (Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)ownerMinionAttackTargetNPC).position, ((Entity)ownerMinionAttackTargetNPC).width, ((Entity)ownerMinionAttackTargetNPC).height))
					{
						num63 = num68;
						num61 = num66;
						num62 = num67;
						num65 = ((Entity)ownerMinionAttackTargetNPC).whoAmI;
					}
				}
			}
			if (num65 == -1)
			{
				for (int l = 0; l < Main.maxNPCs; l++)
				{
					if (!Main.npc[l].CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
					{
						continue;
					}
					float num69 = ((Entity)Main.npc[l]).Center.X;
					float num70 = ((Entity)Main.npc[l]).Center.Y;
					float num71 = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - num69) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - num70);
					if (num71 < num63)
					{
						if (num65 == -1 && num71 <= num64)
						{
							num64 = num71;
							num61 = num69;
							num62 = num70;
						}
						if (Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)Main.npc[l]).position, ((Entity)Main.npc[l]).width, ((Entity)Main.npc[l]).height))
						{
							num63 = num71;
							num61 = num69;
							num62 = num70;
							num65 = l;
						}
					}
				}
			}
			if (num65 == -1 && num64 < num63)
			{
				num63 = num64;
			}
			float num72 = 400f;
			if ((double)((Entity)((ModProjectile)this).Projectile).position.Y > Main.worldSurface * 16.0)
			{
				num72 = 200f;
			}
			if (num63 < num72 + num58 && num65 == -1)
			{
				float num73 = num61 - ((Entity)((ModProjectile)this).Projectile).Center.X;
				if (num73 < -5f)
				{
					flag = true;
					flag2 = false;
				}
				else if (num73 > 5f)
				{
					flag2 = true;
					flag = false;
				}
			}
			else if (num65 >= 0 && num63 < 1000f + num58)
			{
				((ModProjectile)this).Projectile.localAI[0] = num60;
				float num74 = num61 - ((Entity)((ModProjectile)this).Projectile).Center.X;
				if (num74 > 300f || num74 < -300f)
				{
					if (num74 < -50f)
					{
						flag = true;
						flag2 = false;
					}
					else if (num74 > 50f)
					{
						flag2 = true;
						flag = false;
					}
				}
				else if (((ModProjectile)this).Projectile.owner == Main.myPlayer && summonShootCD == 0)
				{
					((ModProjectile)this).Projectile.ai[1] = num59;
					float num75 = 4f;
					Vector2 vector8 = default(Vector2);
					((Vector2)(ref vector8))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).Center.Y - 8f);
					float num76 = num61 - vector8.X + (float)Main.rand.Next(-20, 21);
					float num77 = Math.Abs(num76) * 0.1f;
					num77 = num77 * (float)Main.rand.Next(0, 100) * 0.001f;
					float num78 = num62 - vector8.Y + (float)Main.rand.Next(-20, 21) - num77;
					float num79 = (float)Math.Sqrt(num76 * num76 + num78 * num78);
					if (num79 > 0f)
					{
						num79 = num75 / num79;
					}
					num76 *= num79;
					num78 *= num79;
					int projDamage = ((ModProjectile)this).Projectile.damage;
					float projKB = ((ModProjectile)this).Projectile.knockBack;
					int projType;
					if (Main.rand.Next(100) <= 79)
					{
						projType = ModContent.ProjectileType<NebulaReflectionProShoot1>();
					}
					else
					{
						projType = ModContent.ProjectileType<NebulaReflectionProShoot2>();
						projDamage *= 2;
						projKB = 8f;
					}
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), vector8.X, vector8.Y, num76, num78, projType, projDamage, projKB, Main.myPlayer, 0f, 0f, 0f);
					((ModProjectile)this).Projectile.spriteDirection = directionNumber;
					if (num76 < 0f)
					{
						((ModProjectile)this).Projectile.spriteDirection = 1;
					}
					if (num76 > 0f)
					{
						((ModProjectile)this).Projectile.spriteDirection = -1;
					}
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[1] != 0f)
		{
			flag = false;
			flag2 = false;
		}
		if (0 == 0)
		{
			((ModProjectile)this).Projectile.rotation = 0f;
		}
		((ModProjectile)this).Projectile.tileCollide = true;
		float num104 = 0.2f;
		float num105 = 6f;
		if (num105 < Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y))
		{
			num105 = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
			num104 = 0.3f;
		}
		if (flag)
		{
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X > -3.5)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num104;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num104 * 0.25f;
			}
		}
		else if (flag2)
		{
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < 3.5)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num104;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num104 * 0.25f;
			}
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f - num104 && ((Entity)((ModProjectile)this).Projectile).velocity.X <= num104)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			}
		}
		if (flag || flag2)
		{
			int num106 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
			int j2 = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16;
			if (flag)
			{
				num106--;
			}
			if (flag2)
			{
				num106++;
			}
			num106 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
			if (WorldGen.SolidTile(num106, j2, false))
			{
				flag4 = true;
			}
		}
		if (((Entity)player).position.Y + (float)((Entity)player).height - 8f > ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height)
		{
			flag3 = true;
		}
		Collision.StepUp(ref ((Entity)((ModProjectile)this).Projectile).position, ref ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ref ((ModProjectile)this).Projectile.stepSpeed, ref ((ModProjectile)this).Projectile.gfxOffY, 1, false, 0);
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
		{
			if (!flag3 && (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f || ((Entity)((ModProjectile)this).Projectile).velocity.X > 0f))
			{
				int num107 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
				int j3 = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16 + 1;
				if (flag)
				{
					num107--;
				}
				if (flag2)
				{
					num107++;
				}
				WorldGen.SolidTile(num107, j3, false);
			}
			if (flag4)
			{
				int num108 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
				int num109 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height) / 16 + 1;
				if (!WorldGen.SolidTile(num108, num109, false))
				{
					Tile val = ((Tilemap)(ref Main.tile))[num108, num109];
					if (!((Tile)(ref val)).IsHalfBlock)
					{
						val = ((Tilemap)(ref Main.tile))[num108, num109];
						if ((int)((Tile)(ref val)).Slope <= 0)
						{
							goto IL_132c;
						}
					}
				}
				try
				{
					num108 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
					num109 = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16;
					if (flag)
					{
						num108--;
					}
					if (flag2)
					{
						num108++;
					}
					num108 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
					if (!WorldGen.SolidTile(num108, num109 - 1, false) && !WorldGen.SolidTile(num108, num109 - 2, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -5.1f;
					}
					else if (!WorldGen.SolidTile(num108, num109 - 2, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -7.1f;
					}
					else if (WorldGen.SolidTile(num108, num109 - 5, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -11.1f;
					}
					else if (WorldGen.SolidTile(num108, num109 - 4, false))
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
		goto IL_132c;
		IL_132c:
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > num105)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = num105;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num105)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - num105;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = 1;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			if (((ModProjectile)this).Projectile.localAI[1] == 0f)
			{
				((ModProjectile)this).Projectile.localAI[1] = 1f;
				((ModProjectile)this).Projectile.frame = 1;
			}
			if (((ModProjectile)this).Projectile.frame != 0)
			{
				int num110 = ((ModProjectile)this).Projectile.frameCounter;
				((ModProjectile)this).Projectile.frameCounter = num110 + 1;
				if (((ModProjectile)this).Projectile.frameCounter > 4)
				{
					num110 = ((ModProjectile)this).Projectile.frame;
					((ModProjectile)this).Projectile.frame = num110 + 1;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				if (((ModProjectile)this).Projectile.frame == 4)
				{
					((ModProjectile)this).Projectile.frame = 0;
				}
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
		{
			((ModProjectile)this).Projectile.localAI[1] = 0f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
			{
				((ModProjectile)this).Projectile.frame = 0;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			else if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < -0.8 || (double)((Entity)((ModProjectile)this).Projectile).velocity.X > 0.8)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.frameCounter += (int)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X);
				int num111 = ((ModProjectile)this).Projectile.frameCounter;
				((ModProjectile)this).Projectile.frameCounter = num111 + 1;
				if (((ModProjectile)this).Projectile.frameCounter > 6)
				{
					num111 = ((ModProjectile)this).Projectile.frame;
					((ModProjectile)this).Projectile.frame = num111 + 1;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				if (((ModProjectile)this).Projectile.frame < 5)
				{
					((ModProjectile)this).Projectile.frame = 5;
				}
				if (((ModProjectile)this).Projectile.frame >= 11)
				{
					((ModProjectile)this).Projectile.frame = 5;
				}
			}
			else
			{
				((ModProjectile)this).Projectile.frame = 0;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = 4;
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = 4;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		}
	}
}
