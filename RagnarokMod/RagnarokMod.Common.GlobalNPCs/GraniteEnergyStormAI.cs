using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class GraniteEnergyStormAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int effectFrameCount = 6;

	public int effectFrameY;

	public int rage;

	public int generate;

	public float scalePulse;

	public bool scaleShift;

	public override bool InstancePerEntity => true;

	public string Texture_ges => "ThoriumMod/NPCs/BossGraniteEnergyStorm/GraniteEnergyStorm";

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("GraniteEnergyStorm").Type;
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().granite))
		{
			return;
		}
		npc.frameCounter += 1.0;
		if (npc.frameCounter > 8.0)
		{
			effectFrameY++;
			if (effectFrameY >= 6)
			{
				effectFrameY = 0;
			}
			npc.frameCounter = 0.0;
		}
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().granite))
		{
			Texture2D effectTexture = ModContent.Request<Texture2D>(Texture_ges + "_Effect", (AssetRequestMode)1).Value;
			Rectangle effectFrame = Utils.Frame(effectTexture, 1, 6, 0, effectFrameY, 0, 0);
			Vector2 yOffset = ((Entity)npc).Center;
			if (npc.IsABestiaryIconDummy)
			{
				((Vector2)(ref yOffset))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y + 8f);
			}
			Color color = new Color(255, 255, 255, 150) * 1f;
			SpriteEffects effects = (SpriteEffects)(npc.spriteDirection >= 0);
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_ges + "_Effect2", (AssetRequestMode)1).Value, yOffset - screenPos, (Rectangle?)null, color, npc.rotation, new Vector2(32f, 32f), npc.scale, effects, 0f);
			spriteBatch.Draw(effectTexture, yOffset - screenPos, (Rectangle?)effectFrame, color, 0f, new Vector2(12f, 10f), npc.scale, effects, 0f);
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1636: Unknown result type (might be due to invalid IL or missing references)
		//IL_1641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_170d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1653: Unknown result type (might be due to invalid IL or missing references)
		//IL_165f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_173c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_1827: Unknown result type (might be due to invalid IL or missing references)
		//IL_183a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1909: Unknown result type (might be due to invalid IL or missing references)
		//IL_191c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_186f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1874: Unknown result type (might be due to invalid IL or missing references)
		//IL_1878: Unknown result type (might be due to invalid IL or missing references)
		//IL_187a: Unknown result type (might be due to invalid IL or missing references)
		//IL_187f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1883: Unknown result type (might be due to invalid IL or missing references)
		//IL_1885: Unknown result type (might be due to invalid IL or missing references)
		//IL_188c: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_116b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1113: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Unknown result type (might be due to invalid IL or missing references)
		//IL_111f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_19da: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().granite))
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
			NPCHelper.BatAI(npc, 0, 3.5f);
			npc.TargetClosest(true);
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			rage = 120;
			rage += ((!NPC.npcsFoundForCheckActive[ModContent.NPCType<CoalescedEnergy>()]) ? 25 : 0);
			rage += (((double)npc.life < (double)npc.lifeMax * 0.6) ? 5 : 0);
			rage += (((double)npc.life < (double)npc.lifeMax * 0.3) ? 5 : 0);
			scalePulse += ((!scaleShift) ? 0.01f : (-0.01f));
			if (scalePulse > 0.25f && !scaleShift)
			{
				scaleShift = true;
			}
			if (scalePulse <= 0f)
			{
				scaleShift = false;
			}
			IEntitySource source = ((Entity)npc).GetSource_FromAI((string)null);
			npc.ai[3] += 1f;
			if (npc.ai[3] >= 120f)
			{
				SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int i = 0; i < 8; i++)
				{
					int eng = NPC.NewNPC(source, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)((Entity)npc).whoAmI, (float)i, 0f, 0f, 255);
					if (eng < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, eng, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				npc.ai[3] = -1650f;
			}
			if (npc.ai[3] == 1f)
			{
				SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int j = 0; j < 8; j++)
				{
					if (Main.netMode != 1)
					{
						int eng2 = NPC.NewNPC(source, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<EnergyBarrier>(), 0, (float)((Entity)npc).whoAmI, 0f, (float)j, 0f, 255);
						if (eng2 < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, eng2, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
				npc.netUpdate = true;
			}
			if (!player.dead)
			{
				npc.ai[1] += 1f;
				if (npc.ai[1] >= 180f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 center = ((Entity)npc).Center;
						Projectile.NewProjectile(source, center, ((Entity)npc).DirectionTo(((Entity)player).Center) * 32f, ModContent.ProjectileType<GraniteCharge>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[1] = rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				generate++;
				if (generate > 240 && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					int minionType = ModContent.NPCType<EnergyConduit>();
					int minionCount = 0;
					for (int u = 0; u < Main.maxNPCs; u++)
					{
						NPC target = Main.npc[u];
						if (((Entity)target).active && target.type == minionType)
						{
							minionCount++;
						}
					}
					if (minionCount < 10)
					{
						SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							NPC.NewNPC(source, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, minionType, 0, 0f, 0f, 0f, 0f, 255);
						}
						generate = 0;
					}
				}
			}
			if (!player.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				npc.ai[0] += 1f;
				if (npc.ai[0] >= 400f)
				{
					npc.ai[1] = 0f;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					Vector2 offset = default(Vector2);
					for (int k = 0; k < 1; k++)
					{
						((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-75, 76), (float)Main.rand.Next(-75, 76));
						Dust dust = Dust.NewDustDirect(new Vector2(((Entity)npc).Center.X - 2f, ((Entity)npc).Center.Y - 6f) + offset, 20, 20, 15, 0f, 0f, 255, default(Color), 1.5f);
						dust.noGravity = true;
						dust.velocity = -offset * 0.075f;
					}
				}
				if (npc.ai[0] >= 430f)
				{
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(((Entity)player).Center) * 48f;
					npc.netUpdate = true;
					npc.ai[0] = rage;
				}
			}
			if (npc.ai[0] < 400f)
			{
				npc.directionY = ((((Entity)player).position.Y - 150f > ((Entity)npc).position.Y) ? 1 : (-1));
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -18f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 1.6f;
					if (((Entity)npc).velocity.X > 15f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 1.6f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f;
					}
					if (((Entity)npc).velocity.X < -15f)
					{
						((Entity)npc).velocity.X = -15f;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 18f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 1.6f;
					if (((Entity)npc).velocity.X < -15f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 1.6f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.2f;
					}
					if (((Entity)npc).velocity.X > 15f)
					{
						((Entity)npc).velocity.X = 15f;
					}
				}
				if (npc.directionY == -1 && ((Entity)npc).velocity.Y > -11f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.6f;
					if (((Entity)npc).velocity.Y < -9f)
					{
						((Entity)npc).velocity.Y = -9f;
					}
				}
				else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < 11f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.6f;
					if (((Entity)npc).velocity.Y > 9f)
					{
						((Entity)npc).velocity.Y = 9f;
					}
				}
			}
			npc.rotation -= 0.05f;
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			NPCHelper.BatAI(npc);
			npc.TargetClosest(true);
			Player player2 = Main.player[npc.target];
			if (!((Entity)player2).active || player2.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			rage = 10;
			rage += ((!NPC.npcsFoundForCheckActive[ModContent.NPCType<CoalescedEnergy>()]) ? 60 : 0);
			rage += (((double)npc.life < (double)npc.lifeMax * 0.5) ? 40 : 0);
			rage += (((double)npc.life < (double)npc.lifeMax * 0.25) ? 40 : 0);
			scalePulse += ((!scaleShift) ? 0.01f : (-0.01f));
			if (scalePulse > 0.25f && !scaleShift)
			{
				scaleShift = true;
			}
			if (scalePulse <= 0f)
			{
				scaleShift = false;
			}
			IEntitySource source2 = ((Entity)npc).GetSource_FromAI((string)null);
			npc.ai[3] += 1f;
			if (npc.ai[3] >= 120f)
			{
				SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int l = 0; l < 8; l++)
				{
					int eng3 = NPC.NewNPC(source2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)((Entity)npc).whoAmI, (float)l, 0f, 0f, 255);
					if (eng3 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, eng3, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				npc.ai[3] = -1500f;
			}
			if (npc.ai[3] == 1f)
			{
				SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int m = 0; m < 8; m++)
				{
					if (Main.netMode != 1)
					{
						int eng4 = NPC.NewNPC(source2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<EnergyBarrier>(), 0, (float)((Entity)npc).whoAmI, 0f, (float)m, 0f, 255);
						if (eng4 < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, eng4, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
				npc.netUpdate = true;
			}
			if (!player2.dead && (double)npc.life < (double)npc.lifeMax * 0.75)
			{
				npc.ai[1] += 1f;
				if (npc.ai[1] >= 180f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 pos = ((Entity)npc).Center;
						Vector2 destinationToPlayer = ((Entity)player2).DirectionFrom(pos);
						Projectile.NewProjectile(source2, pos, destinationToPlayer * 14f, ModContent.ProjectileType<GraniteCharge>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[1] = rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				generate++;
				if (generate > 540 && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
				{
					int minionType2 = ModContent.NPCType<EnergyConduit>();
					int minionCount2 = 0;
					for (int n = 0; n < Main.maxNPCs; n++)
					{
						NPC target2 = Main.npc[n];
						if (((Entity)target2).active && target2.type == minionType2)
						{
							minionCount2++;
						}
					}
					if (minionCount2 < 6)
					{
						SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							NPC.NewNPC(source2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, minionType2, 0, 0f, 0f, 0f, 0f, 255);
						}
						generate = 0;
					}
				}
			}
			if (!player2.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
			{
				npc.ai[0] += 1f;
				if (npc.ai[0] >= 510f)
				{
					npc.ai[1] = 0f;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					Vector2 offset2 = default(Vector2);
					for (int num = 0; num < 1; num++)
					{
						((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-75, 76), (float)Main.rand.Next(-75, 76));
						Dust dust2 = Dust.NewDustDirect(new Vector2(((Entity)npc).Center.X - 2f, ((Entity)npc).Center.Y - 6f) + offset2, 20, 20, 15, 0f, 0f, 255, default(Color), 1.5f);
						dust2.noGravity = true;
						dust2.velocity = -offset2 * 0.075f;
					}
				}
				if (npc.ai[0] >= 600f)
				{
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(((Entity)player2).Center) * 15f;
					npc.netUpdate = true;
					npc.ai[0] = rage;
				}
			}
			if (npc.ai[0] < 510f)
			{
				npc.directionY = ((((Entity)player2).position.Y - 150f > ((Entity)npc).position.Y) ? 1 : (-1));
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.4f;
					if (((Entity)npc).velocity.X > 2f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.4f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.08f;
					}
					if (((Entity)npc).velocity.X < -2f)
					{
						((Entity)npc).velocity.X = -2f;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.4f;
					if (((Entity)npc).velocity.X < -2f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.4f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.08f;
					}
					if (((Entity)npc).velocity.X > 2f)
					{
						((Entity)npc).velocity.X = 2f;
					}
				}
				if (npc.directionY == -1 && ((Entity)npc).velocity.Y > -2f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.15f;
					if (((Entity)npc).velocity.Y < -2f)
					{
						((Entity)npc).velocity.Y = -2f;
					}
				}
				else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < 2f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.15f;
					if (((Entity)npc).velocity.Y > 2f)
					{
						((Entity)npc).velocity.Y = 2f;
					}
				}
			}
			npc.rotation -= 0.05f;
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			NPCHelper.BatAI(npc);
			npc.TargetClosest(true);
			Player player3 = Main.player[npc.target];
			if (!((Entity)player3).active || player3.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			rage = 0;
			rage += ((!NPC.npcsFoundForCheckActive[ModContent.NPCType<CoalescedEnergy>()]) ? 60 : 0);
			rage += (((double)npc.life < (double)npc.lifeMax * 0.5) ? 35 : 0);
			rage += (((double)npc.life < (double)npc.lifeMax * 0.25) ? 35 : 0);
			scalePulse += ((!scaleShift) ? 0.01f : (-0.01f));
			if (scalePulse > 0.25f && !scaleShift)
			{
				scaleShift = true;
			}
			if (scalePulse <= 0f)
			{
				scaleShift = false;
			}
			IEntitySource source3 = ((Entity)npc).GetSource_FromAI((string)null);
			npc.ai[3] += 1f;
			if (npc.ai[3] >= 120f)
			{
				SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int num2 = 0; num2 < 8; num2++)
				{
					int eng5 = NPC.NewNPC(source3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)((Entity)npc).whoAmI, (float)num2, 0f, 0f, 255);
					if (eng5 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, eng5, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				npc.ai[3] = -1500f;
			}
			if (npc.ai[3] == 1f)
			{
				SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int num3 = 0; num3 < 8; num3++)
				{
					if (Main.netMode != 1)
					{
						int eng6 = NPC.NewNPC(source3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<EnergyBarrier>(), 0, (float)((Entity)npc).whoAmI, 0f, (float)num3, 0f, 255);
						if (eng6 < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, eng6, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
				npc.netUpdate = true;
			}
			if (!player3.dead && (double)npc.life < (double)npc.lifeMax * 0.75)
			{
				npc.ai[1] += 1f;
				if (npc.ai[1] >= 180f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 pos2 = ((Entity)npc).Center;
						Vector2 destinationToPlayer2 = ((Entity)player3).DirectionFrom(pos2);
						Projectile.NewProjectile(source3, pos2, destinationToPlayer2 * 13f, ModContent.ProjectileType<GraniteCharge>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[1] = rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				generate++;
				if (generate > 540 && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
				{
					int minionType3 = ModContent.NPCType<EnergyConduit>();
					int minionCount3 = 0;
					for (int num4 = 0; num4 < Main.maxNPCs; num4++)
					{
						NPC target3 = Main.npc[num4];
						if (((Entity)target3).active && target3.type == minionType3)
						{
							minionCount3++;
						}
					}
					if (minionCount3 < 6)
					{
						SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							NPC.NewNPC(source3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, minionType3, 0, 0f, 0f, 0f, 0f, 255);
						}
						generate = 0;
					}
				}
			}
			if (!player3.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
			{
				npc.ai[0] += 1f;
				if (npc.ai[0] >= 510f)
				{
					npc.ai[1] = 0f;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					Vector2 offset3 = default(Vector2);
					for (int num5 = 0; num5 < 1; num5++)
					{
						((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-75, 76), (float)Main.rand.Next(-75, 76));
						Dust dust3 = Dust.NewDustDirect(new Vector2(((Entity)npc).Center.X - 2f, ((Entity)npc).Center.Y - 6f) + offset3, 20, 20, 15, 0f, 0f, 255, default(Color), 1.5f);
						dust3.noGravity = true;
						dust3.velocity = -offset3 * 0.075f;
					}
				}
				if (npc.ai[0] >= 600f)
				{
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(((Entity)player3).Center) * 13f;
					npc.netUpdate = true;
					npc.ai[0] = rage;
				}
			}
			if (npc.ai[0] < 510f)
			{
				npc.directionY = ((((Entity)player3).position.Y - 150f > ((Entity)npc).position.Y) ? 1 : (-1));
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.4f;
					if (((Entity)npc).velocity.X > 2f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.4f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.08f;
					}
					if (((Entity)npc).velocity.X < -2f)
					{
						((Entity)npc).velocity.X = -2f;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.4f;
					if (((Entity)npc).velocity.X < -2f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.4f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.08f;
					}
					if (((Entity)npc).velocity.X > 2f)
					{
						((Entity)npc).velocity.X = 2f;
					}
				}
				if (npc.directionY == -1 && ((Entity)npc).velocity.Y > -2f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.15f;
					if (((Entity)npc).velocity.Y < -2f)
					{
						((Entity)npc).velocity.Y = -2f;
					}
				}
				else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < 2f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.15f;
					if (((Entity)npc).velocity.Y > 2f)
					{
						((Entity)npc).velocity.Y = 2f;
					}
				}
			}
			npc.rotation -= 0.05f;
			return false;
		}
		return true;
	}
}
