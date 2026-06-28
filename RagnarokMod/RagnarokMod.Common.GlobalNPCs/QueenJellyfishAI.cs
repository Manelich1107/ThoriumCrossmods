using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class QueenJellyfishAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int whirlPoolTimer;

	public int bubbleTimer;

	public int spawnType = 1;

	public int spawnFrequency;

	public float speed;

	public int attackFrequency;

	public int diverOffset;

	public int counting;

	public int counter;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("QueenJellyfish").Type;
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isBossrush && !CalamityGamemodeCheck.isRevengeance) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
		{
			return;
		}
		if (whirlPoolTimer < 60)
		{
			counting++;
			if (counting >= 64)
			{
				counting = 0;
				counter = 0;
				diverOffset = 6;
			}
			if (counting >= 8 && counting < 16)
			{
				counter = 1;
				diverOffset = 6;
			}
			if (counting >= 16 && counting < 24)
			{
				counter = 2;
				diverOffset = 6;
			}
			if (counting >= 24 && counting < 32)
			{
				counter = 3;
				diverOffset = 0;
			}
			if (counting >= 32 && counting < 40)
			{
				counter = 4;
				diverOffset = -10;
			}
			if (counting >= 40 && counting < 48)
			{
				counter = 5;
				diverOffset = -10;
			}
			if (counting >= 48 && counting < 56)
			{
				counter = 6;
				diverOffset = 0;
			}
			if (counting >= 56 && counting < 64)
			{
				counter = 7;
				diverOffset = 6;
			}
		}
		else
		{
			counter = 5;
			diverOffset = -10;
		}
		npc.frame.Y = counter * frameHeight;
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isBossrush || CalamityGamemodeCheck.isRevengeance) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
		{
			Texture2D value = ModContent.Request<Texture2D>("ThoriumMod/NPCs/BossQueenJellyfish/QueenJellyfish_Effect", (AssetRequestMode)1).Value;
			Vector2 center = ((Entity)npc).Center;
			if (npc.IsABestiaryIconDummy)
			{
				((Vector2)(ref center))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y + 14f);
			}
			if (counter <= 2 || counter == 7)
			{
				center.Y -= 58f;
			}
			if (counter == 3 || counter == 6)
			{
				center.Y -= 24f;
			}
			if (counter == 4 || counter == 5)
			{
				center.Y -= 0f;
			}
			SpriteEffects spriteEffects = (SpriteEffects)(npc.spriteDirection >= 0);
			Vector2 vector = center - screenPos;
			Vector2 vector2 = default(Vector2);
			((Vector2)(ref vector2))._002Ector((float)(value.Width / 2), (float)(value.Height / 2 / Main.npcFrameCount[npc.type] + 46));
			spriteBatch.Draw(value, vector, (Rectangle?)null, drawColor, npc.rotation, vector2, npc.scale, spriteEffects, 0f);
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_23ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1716: Unknown result type (might be due to invalid IL or missing references)
		//IL_171c: Unknown result type (might be due to invalid IL or missing references)
		//IL_115a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2730: Unknown result type (might be due to invalid IL or missing references)
		//IL_2736: Unknown result type (might be due to invalid IL or missing references)
		//IL_273b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2765: Expected O, but got Unknown
		//IL_1f69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a8a: Expected O, but got Unknown
		//IL_128e: Unknown result type (might be due to invalid IL or missing references)
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Expected O, but got Unknown
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2602: Unknown result type (might be due to invalid IL or missing references)
		//IL_2628: Unknown result type (might be due to invalid IL or missing references)
		//IL_262b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2651: Unknown result type (might be due to invalid IL or missing references)
		//IL_2654: Unknown result type (might be due to invalid IL or missing references)
		//IL_267a: Unknown result type (might be due to invalid IL or missing references)
		//IL_267d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1916: Unknown result type (might be due to invalid IL or missing references)
		//IL_191b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1920: Unknown result type (might be due to invalid IL or missing references)
		//IL_1924: Unknown result type (might be due to invalid IL or missing references)
		//IL_1927: Unknown result type (might be due to invalid IL or missing references)
		//IL_194d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1950: Unknown result type (might be due to invalid IL or missing references)
		//IL_1976: Unknown result type (might be due to invalid IL or missing references)
		//IL_1979: Unknown result type (might be due to invalid IL or missing references)
		//IL_199f: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_22cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_209d: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2300: Unknown result type (might be due to invalid IL or missing references)
		//IL_2305: Unknown result type (might be due to invalid IL or missing references)
		//IL_2309: Unknown result type (might be due to invalid IL or missing references)
		//IL_230b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2310: Unknown result type (might be due to invalid IL or missing references)
		//IL_2314: Unknown result type (might be due to invalid IL or missing references)
		//IL_2316: Unknown result type (might be due to invalid IL or missing references)
		//IL_231e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1625: Unknown result type (might be due to invalid IL or missing references)
		//IL_162a: Unknown result type (might be due to invalid IL or missing references)
		//IL_162e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1630: Unknown result type (might be due to invalid IL or missing references)
		//IL_1635: Unknown result type (might be due to invalid IL or missing references)
		//IL_1639: Unknown result type (might be due to invalid IL or missing references)
		//IL_163b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1643: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2544: Unknown result type (might be due to invalid IL or missing references)
		//IL_254f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1869: Unknown result type (might be due to invalid IL or missing references)
		//IL_1874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
		{
			return true;
		}
		if (CalamityGamemodeCheck.isBossrush)
		{
			if (OtherModsCompat.tbr_loaded)
			{
				return true;
			}
			if (ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return true;
			}
			if (ModContent.GetInstance<BossConfig>().jelly != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return true;
			}
			NPCHelper.BatAI(npc, thorium.Find<ModNPC>("QueenJellyfish").AIType, 3.5f);
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				whirlPoolTimer = 0;
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			if (((Entity)player).position.Y < ((Entity)npc).position.Y + 300f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1f : 0.1f);
			}
			if (((Entity)player).position.Y > ((Entity)npc).position.Y + 300f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1f : 0.1f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
			if (whirlPoolTimer <= 0)
			{
				if (npc.rotation <= 0.35f && npc.rotation >= -0.35f)
				{
					npc.rotation += 0.01f * (float)((Entity)npc).direction;
				}
				if (npc.rotation > 0.35f)
				{
					npc.rotation = 0.34f;
				}
				if (npc.rotation < -0.35f)
				{
					npc.rotation = -0.34f;
				}
			}
			else
			{
				npc.rotation = 0f;
			}
			npc.ai[0] += 1f;
			npc.ai[1] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			bubbleTimer++;
			IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
			if (whirlPoolTimer < 90)
			{
				if (spawnType > 0)
				{
					if (npc.ai[0] >= 0f)
					{
						int num = 0;
						for (int i = 0; i < Main.maxNPCs; i++)
						{
							NPC npc4 = Main.npc[i];
							if (((Entity)npc4).active && npc4.type == ModContent.NPCType<ZealousJellyfish>())
							{
								num++;
							}
						}
						if (num < 3 && Main.netMode != 1)
						{
							int num2 = NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<ZealousJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
							if (num2 < Main.maxNPCs && Main.netMode == 2)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, num2, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						npc.ai[0] = -300 + spawnFrequency;
					}
					if (spawnType > 1)
					{
						if (npc.ai[1] >= 0f)
						{
							int num3 = 0;
							for (int j = 0; j < Main.maxNPCs; j++)
							{
								NPC npc5 = Main.npc[j];
								if (((Entity)npc5).active && npc5.type == ModContent.NPCType<SpittingJellyfish>())
								{
									num3++;
								}
							}
							if (num3 < 3 && Main.netMode != 1)
							{
								int num4 = NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<SpittingJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
								if (num4 < Main.maxNPCs && Main.netMode == 2)
								{
									NetMessage.SendData(23, -1, -1, (NetworkText)null, num4, 0f, 0f, 0f, 0, 0, 0);
								}
								npc.ai[1] = -600 + spawnFrequency;
								npc.netUpdate = true;
							}
						}
						if (spawnType > 2 && npc.ai[2] >= 0f)
						{
							int num5 = 0;
							for (int k = 0; k < Main.maxNPCs; k++)
							{
								NPC npc6 = Main.npc[k];
								if (((Entity)npc6).active && npc6.type == ModContent.NPCType<DistractingJellyfish>())
								{
									num5++;
								}
							}
							if (num5 < 3 && Main.netMode != 1)
							{
								int num6 = NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<DistractingJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
								if (num6 < Main.maxNPCs && Main.netMode == 2)
								{
									NetMessage.SendData(23, -1, -1, (NetworkText)null, num6, 0f, 0f, 0f, 0, 0, 0);
								}
								npc.ai[2] = -180 + spawnFrequency;
								npc.netUpdate = true;
							}
						}
					}
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.8)
				{
					speed = 18f;
					spawnType = 1;
					attackFrequency = 0;
					spawnFrequency = 20;
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.6 && (double)npc.life < (double)npc.lifeMax * 0.8)
				{
					speed = 20f;
					spawnType = 2;
					attackFrequency = 140;
					spawnFrequency = 40;
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.4 && (double)npc.life < (double)npc.lifeMax * 0.6)
				{
					speed = 22f;
					spawnType = 3;
					attackFrequency = 180;
					spawnFrequency = 60;
				}
				if ((double)npc.life < (double)npc.lifeMax * 0.4)
				{
					speed = 25f;
					spawnType = 3;
					attackFrequency = 240;
					spawnFrequency = 70;
				}
				if ((double)npc.life < (double)npc.lifeMax * 0.6 && !player.dead && bubbleTimer >= 0 && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 center = ((Entity)npc).Center;
						Vector2 vector = ((Entity)player).DirectionFrom(center);
						Projectile.NewProjectile(source_FromAI, center, vector * speed, ModContent.ProjectileType<BubbleBomb>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					bubbleTimer = -300 + attackFrequency;
				}
			}
			else
			{
				bubbleTimer = -300 + attackFrequency;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.4)
			{
				whirlPoolTimer++;
				if (whirlPoolTimer > 0 && whirlPoolTimer < 89)
				{
					if (((Entity)npc).velocity.X < 40f && ((Entity)npc).velocity.X > -40f)
					{
						if (((Entity)player).position.X > ((Entity)npc).position.X + 50f || ((Entity)player).position.X < ((Entity)npc).position.X - 50f)
						{
							((Entity)npc).velocity.X *= 1.05f;
						}
						else
						{
							((Entity)npc).velocity.X = ((Entity)player).velocity.X * 1.1f;
						}
					}
					for (int l = 0; l < 5; l++)
					{
						int num7 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height + 550, 29, 0f, -8f, 100, default(Color), 3f);
						Main.dust[num7].noGravity = true;
					}
				}
				if (whirlPoolTimer > 90)
				{
					npc.defense = 7 * npc.defDefense;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
				}
				else
				{
					npc.defense = npc.defDefense;
				}
				if (Main.netMode != 1)
				{
					int num8 = 111;
					int num9 = 12;
					if (whirlPoolTimer <= num8 && whirlPoolTimer > num8 - 2 * num9)
					{
						int num10 = ModContent.ProjectileType<QueenTorrent>();
						for (int m = 0; m < num9; m++)
						{
							if (whirlPoolTimer == num8 - 2 * m)
							{
								int num11 = 100 + 40 * m;
								float num12 = ((m >= 9) ? 3f : ((m >= 7) ? 2f : ((m < 5) ? 0f : 1f)));
								Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + (float)num11, 0f, 0f, num10, 25, 0f, Main.myPlayer, num12, 0f, 0f);
							}
						}
					}
				}
				if (whirlPoolTimer == 540 && Main.netMode != 2)
				{
					Vector2 vector2 = ((Entity)npc).position + new Vector2((float)Main.rand.Next(((Entity)npc).width - 8), (float)Main.rand.Next(((Entity)npc).height / 2));
					Gore.NewGore(source_FromAI, vector2, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore1").Type, 1f);
					Gore.NewGore(source_FromAI, vector2, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore2").Type, 1f);
					Gore.NewGore(source_FromAI, vector2, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore3").Type, 1f);
					Gore.NewGore(source_FromAI, vector2, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore4").Type, 1f);
				}
				if (whirlPoolTimer > 600)
				{
					whirlPoolTimer = -600;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.4 && Main.expertMode && whirlPoolTimer > 60)
			{
				if (npc.localAI[0] == 0f)
				{
					if (Main.netMode != 1)
					{
						for (int n = 0; n < 6; n++)
						{
							if (Projectile.NewProjectile((IEntitySource)new TentacleEntitySource((Entity)(object)npc, n, (string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<QueenJellyfishArm>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f) == 1000)
							{
								((Entity)npc).active = false;
								return false;
							}
						}
					}
					npc.localAI[0] = 1f;
				}
				return true;
			}
			npc.rotation /= 5f;
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			if (ModContent.GetInstance<BossConfig>().jelly != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return true;
			}
			NPCHelper.BatAI(npc, thorium.Find<ModNPC>("QueenJellyfish").AIType, 1.6f);
			Player player2 = Main.player[npc.target];
			if (!((Entity)player2).active || player2.dead)
			{
				whirlPoolTimer = 0;
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			if (((Entity)player2).position.Y < ((Entity)npc).position.Y + 225f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.6f : 0.16f);
			}
			if (((Entity)player2).position.Y > ((Entity)npc).position.Y + 225f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.6f : 0.16f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
			if (whirlPoolTimer <= 0)
			{
				if (npc.rotation <= 0.35f && npc.rotation >= -0.35f)
				{
					npc.rotation += 0.01f * (float)((Entity)npc).direction;
				}
				if (npc.rotation > 0.35f)
				{
					npc.rotation = 0.34f;
				}
				if (npc.rotation < -0.35f)
				{
					npc.rotation = -0.34f;
				}
			}
			else
			{
				npc.rotation = 0f;
			}
			npc.ai[0] += 1f;
			npc.ai[1] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			bubbleTimer++;
			IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
			if (whirlPoolTimer < 60)
			{
				if (spawnType > 0)
				{
					if (npc.ai[0] >= 0f)
					{
						int num13 = 0;
						for (int num14 = 0; num14 < Main.maxNPCs; num14++)
						{
							NPC npc7 = Main.npc[num14];
							if (((Entity)npc7).active && npc7.type == ModContent.NPCType<ZealousJellyfish>())
							{
								num13++;
							}
						}
						if (num13 < 4 && Main.netMode != 1)
						{
							int num15 = NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<ZealousJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
							if (num15 < Main.maxNPCs && Main.netMode == 2)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, num15, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						npc.ai[0] = -300 + spawnFrequency;
					}
					if (spawnType > 1)
					{
						if (npc.ai[1] >= 0f)
						{
							int num16 = 0;
							for (int num17 = 0; num17 < Main.maxNPCs; num17++)
							{
								NPC npc8 = Main.npc[num17];
								if (((Entity)npc8).active && npc8.type == ModContent.NPCType<SpittingJellyfish>())
								{
									num16++;
								}
							}
							if (num16 < 4 && Main.netMode != 1)
							{
								int num18 = NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<SpittingJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
								if (num18 < Main.maxNPCs && Main.netMode == 2)
								{
									NetMessage.SendData(23, -1, -1, (NetworkText)null, num18, 0f, 0f, 0f, 0, 0, 0);
								}
								npc.ai[1] = -600 + spawnFrequency;
								npc.netUpdate = true;
							}
						}
						if (spawnType > 2 && npc.ai[2] >= 0f)
						{
							int num19 = 0;
							for (int num20 = 0; num20 < Main.maxNPCs; num20++)
							{
								NPC npc9 = Main.npc[num20];
								if (((Entity)npc9).active && npc9.type == ModContent.NPCType<DistractingJellyfish>())
								{
									num19++;
								}
							}
							if (num19 < 4 && Main.netMode != 1)
							{
								int num21 = NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<DistractingJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
								if (num21 < Main.maxNPCs && Main.netMode == 2)
								{
									NetMessage.SendData(23, -1, -1, (NetworkText)null, num21, 0f, 0f, 0f, 0, 0, 0);
								}
								npc.ai[2] = -180 + spawnFrequency;
								npc.netUpdate = true;
							}
						}
					}
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.8)
				{
					speed = 7f;
					spawnType = 1;
					attackFrequency = 0;
					spawnFrequency = 0;
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.6 && (double)npc.life < (double)npc.lifeMax * 0.8)
				{
					speed = 8f;
					spawnType = 2;
					attackFrequency = 100;
					spawnFrequency = 30;
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.4 && (double)npc.life < (double)npc.lifeMax * 0.6)
				{
					speed = 9f;
					spawnType = 3;
					attackFrequency = 170;
					spawnFrequency = 45;
				}
				if ((double)npc.life < (double)npc.lifeMax * 0.4)
				{
					speed = 11f;
					spawnType = 3;
					attackFrequency = 225;
					spawnFrequency = 60;
				}
				if ((double)npc.life < (double)npc.lifeMax * 0.6 && !player2.dead && bubbleTimer >= 0 && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 center2 = ((Entity)npc).Center;
						Vector2 vector3 = ((Entity)player2).DirectionFrom(center2);
						Projectile.NewProjectile(source_FromAI2, center2, vector3 * speed, ModContent.ProjectileType<BubbleBomb>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					bubbleTimer = -300 + attackFrequency;
				}
			}
			else
			{
				bubbleTimer = -300 + attackFrequency;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.4)
			{
				whirlPoolTimer++;
				if (whirlPoolTimer > 0 && whirlPoolTimer < 59)
				{
					for (int num22 = 0; num22 < 5; num22++)
					{
						int num23 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height + 550, 29, 0f, -8f, 100, default(Color), 3f);
						Main.dust[num23].noGravity = true;
					}
				}
				if (whirlPoolTimer > 60)
				{
					npc.defense = 6 * npc.defDefense;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
				}
				else
				{
					npc.defense = npc.defDefense;
				}
				if (Main.netMode != 1)
				{
					int num24 = 81;
					int num25 = 12;
					if (whirlPoolTimer <= num24 && whirlPoolTimer > num24 - 2 * num25)
					{
						int num26 = ModContent.ProjectileType<QueenTorrent>();
						for (int num27 = 0; num27 < num25; num27++)
						{
							if (whirlPoolTimer == num24 - 2 * num27)
							{
								int num28 = 100 + 40 * num27;
								float num29 = ((num27 >= 9) ? 3f : ((num27 >= 7) ? 2f : ((num27 < 5) ? 0f : 1f)));
								Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + (float)num28, 0f, 0f, num26, 25, 0f, Main.myPlayer, num29, 0f, 0f);
							}
						}
					}
				}
				if (whirlPoolTimer == 540 && Main.netMode != 2)
				{
					Vector2 vector4 = ((Entity)npc).position + new Vector2((float)Main.rand.Next(((Entity)npc).width - 8), (float)Main.rand.Next(((Entity)npc).height / 2));
					Gore.NewGore(source_FromAI2, vector4, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore1").Type, 1f);
					Gore.NewGore(source_FromAI2, vector4, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore2").Type, 1f);
					Gore.NewGore(source_FromAI2, vector4, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore3").Type, 1f);
					Gore.NewGore(source_FromAI2, vector4, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore4").Type, 1f);
				}
				if (whirlPoolTimer > 600)
				{
					whirlPoolTimer = -600;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.4 && Main.expertMode && whirlPoolTimer > 60)
			{
				if (npc.localAI[0] == 0f)
				{
					if (Main.netMode != 1)
					{
						for (int num30 = 0; num30 < 6; num30++)
						{
							if (Projectile.NewProjectile((IEntitySource)new TentacleEntitySource((Entity)(object)npc, num30, (string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<QueenJellyfishArm>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f) == 1000)
							{
								((Entity)npc).active = false;
								return false;
							}
						}
					}
					npc.localAI[0] = 1f;
				}
				return true;
			}
			npc.rotation /= 5f;
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			NPCHelper.BatAI(npc, thorium.Find<ModNPC>("QueenJellyfish").AIType, 1.2f);
			Player player3 = Main.player[npc.target];
			if (!((Entity)player3).active || player3.dead)
			{
				whirlPoolTimer = 0;
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			if (((Entity)player3).position.Y < ((Entity)npc).position.Y + 225f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.2f : 0.12f);
			}
			if (((Entity)player3).position.Y > ((Entity)npc).position.Y + 225f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.2f : 0.12f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -15f, 15f);
			if (whirlPoolTimer <= 0)
			{
				if (npc.rotation <= 0.35f && npc.rotation >= -0.35f)
				{
					npc.rotation += 0.01f * (float)((Entity)npc).direction;
				}
				if (npc.rotation > 0.35f)
				{
					npc.rotation = 0.34f;
				}
				if (npc.rotation < -0.35f)
				{
					npc.rotation = -0.34f;
				}
			}
			else
			{
				npc.rotation = 0f;
			}
			npc.ai[0] += 1f;
			npc.ai[1] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			bubbleTimer++;
			IEntitySource source_FromAI3 = ((Entity)npc).GetSource_FromAI((string)null);
			if (whirlPoolTimer < 60)
			{
				if (spawnType > 0)
				{
					if (npc.ai[0] >= 0f)
					{
						int num31 = 0;
						for (int num32 = 0; num32 < Main.maxNPCs; num32++)
						{
							NPC npc10 = Main.npc[num32];
							if (((Entity)npc10).active && npc10.type == ModContent.NPCType<ZealousJellyfish>())
							{
								num31++;
							}
						}
						if (num31 < 3 && Main.netMode != 1)
						{
							int num33 = NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<ZealousJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
							if (num33 < Main.maxNPCs && Main.netMode == 2)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, num33, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						npc.ai[0] = -300 + spawnFrequency;
					}
					if (spawnType > 1)
					{
						if (npc.ai[1] >= 0f)
						{
							int num34 = 0;
							for (int num35 = 0; num35 < Main.maxNPCs; num35++)
							{
								NPC npc11 = Main.npc[num35];
								if (((Entity)npc11).active && npc11.type == ModContent.NPCType<SpittingJellyfish>())
								{
									num34++;
								}
							}
							if (num34 < 3 && Main.netMode != 1)
							{
								int num36 = NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<SpittingJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
								if (num36 < Main.maxNPCs && Main.netMode == 2)
								{
									NetMessage.SendData(23, -1, -1, (NetworkText)null, num36, 0f, 0f, 0f, 0, 0, 0);
								}
								npc.ai[1] = -600 + spawnFrequency;
								npc.netUpdate = true;
							}
						}
						if (spawnType > 2 && npc.ai[2] >= 0f)
						{
							int num37 = 0;
							for (int num38 = 0; num38 < Main.maxNPCs; num38++)
							{
								NPC npc12 = Main.npc[num38];
								if (((Entity)npc12).active && npc12.type == ModContent.NPCType<DistractingJellyfish>())
								{
									num37++;
								}
							}
							if (num37 < 3 && Main.netMode != 1)
							{
								int num39 = NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<DistractingJellyfish>(), 0, (float)((Entity)npc).whoAmI, 0f, 0f, 0f, 255);
								if (num39 < Main.maxNPCs && Main.netMode == 2)
								{
									NetMessage.SendData(23, -1, -1, (NetworkText)null, num39, 0f, 0f, 0f, 0, 0, 0);
								}
								npc.ai[2] = -180 + spawnFrequency;
								npc.netUpdate = true;
							}
						}
					}
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.8)
				{
					speed = 7f;
					spawnType = 1;
					attackFrequency = 0;
					spawnFrequency = 0;
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.6 && (double)npc.life < (double)npc.lifeMax * 0.8)
				{
					speed = 8f;
					spawnType = 2;
					attackFrequency = 100;
					spawnFrequency = 30;
				}
				if ((double)npc.life >= (double)npc.lifeMax * 0.4 && (double)npc.life < (double)npc.lifeMax * 0.6)
				{
					speed = 9f;
					spawnType = 3;
					attackFrequency = 160;
					spawnFrequency = 45;
				}
				if ((double)npc.life < (double)npc.lifeMax * 0.4)
				{
					speed = 11f;
					spawnType = 3;
					attackFrequency = 220;
					spawnFrequency = 60;
				}
				if ((double)npc.life < (double)npc.lifeMax * 0.6 && !player3.dead && bubbleTimer >= 0 && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 center3 = ((Entity)npc).Center;
						Vector2 vector5 = ((Entity)player3).DirectionFrom(center3);
						Projectile.NewProjectile(source_FromAI3, center3, vector5 * speed, ModContent.ProjectileType<BubbleBomb>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					bubbleTimer = -300 + attackFrequency;
				}
			}
			else
			{
				bubbleTimer = -300 + attackFrequency;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.4)
			{
				whirlPoolTimer++;
				if (whirlPoolTimer > 0 && whirlPoolTimer < 59)
				{
					for (int num40 = 0; num40 < 5; num40++)
					{
						int num41 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height + 550, 29, 0f, -8f, 100, default(Color), 3f);
						Main.dust[num41].noGravity = true;
					}
				}
				if (whirlPoolTimer > 60)
				{
					npc.defense = 6 * npc.defDefense;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
				}
				else
				{
					npc.defense = npc.defDefense;
				}
				if (Main.netMode != 1)
				{
					int num42 = 81;
					int num43 = 12;
					if (whirlPoolTimer <= num42 && whirlPoolTimer > num42 - 2 * num43)
					{
						int num44 = ModContent.ProjectileType<QueenTorrent>();
						for (int num45 = 0; num45 < num43; num45++)
						{
							if (whirlPoolTimer == num42 - 2 * num45)
							{
								int num46 = 100 + 40 * num45;
								float num47 = ((num45 >= 9) ? 3f : ((num45 >= 7) ? 2f : ((num45 < 5) ? 0f : 1f)));
								Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + (float)num46, 0f, 0f, num44, 25, 0f, Main.myPlayer, num47, 0f, 0f);
							}
						}
					}
				}
				if (whirlPoolTimer == 540 && Main.netMode != 2)
				{
					Vector2 vector6 = ((Entity)npc).position + new Vector2((float)Main.rand.Next(((Entity)npc).width - 8), (float)Main.rand.Next(((Entity)npc).height / 2));
					Gore.NewGore(source_FromAI3, vector6, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore1").Type, 1f);
					Gore.NewGore(source_FromAI3, vector6, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore2").Type, 1f);
					Gore.NewGore(source_FromAI3, vector6, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore3").Type, 1f);
					Gore.NewGore(source_FromAI3, vector6, ((Entity)npc).velocity, thorium.Find<ModGore>("QueenJellyfishWhirlpoolGore4").Type, 1f);
				}
				if (whirlPoolTimer > 600)
				{
					whirlPoolTimer = -600;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.4 && Main.expertMode && whirlPoolTimer > 60)
			{
				if (npc.localAI[0] == 0f)
				{
					if (Main.netMode != 1)
					{
						for (int num48 = 0; num48 < 6; num48++)
						{
							if (Projectile.NewProjectile((IEntitySource)new TentacleEntitySource((Entity)(object)npc, num48, (string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<QueenJellyfishArm>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f) == 1000)
							{
								((Entity)npc).active = false;
								return false;
							}
						}
					}
					npc.localAI[0] = 1f;
				}
				return true;
			}
			npc.rotation /= 5f;
			return false;
		}
		return true;
	}
}
