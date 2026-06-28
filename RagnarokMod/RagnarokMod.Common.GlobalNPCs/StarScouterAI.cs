using System;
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
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class StarScouterAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int framecounter = 0;

	public int counter;

	public int rage;

	public int laserTarget;

	public bool tripleSpawn;

	public int tripleSpawnTimer;

	public int animation_laserCannon;

	public int animation_laserCannonCount;

	public int animation_eyeCore;

	public int animation_eyeCoreCount;

	public int animation_eyeCore2;

	public int animation_eyeCoreCount2;

	public string Texture_scouter = "ThoriumMod/NPCs/BossStarScouter/StarScouter";

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("StarScouter").Type;
	}

	public bool NoMinions()
	{
		return !NPC.npcsFoundForCheckActive[ModContent.NPCType<PyroCore>()] && !NPC.npcsFoundForCheckActive[ModContent.NPCType<BioCore>()] && !NPC.npcsFoundForCheckActive[ModContent.NPCType<CryoCore>()];
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
		{
			return;
		}
		if (framecounter > 3)
		{
			counter++;
			if (counter >= 6)
			{
				counter = 0;
			}
			framecounter = 0;
		}
		npc.frame.Y = counter * frameHeight;
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
		{
			return;
		}
		Rectangle value1 = default(Rectangle);
		((Rectangle)(ref value1))._002Ector(0, 0, 186, 84);
		value1.Y += 84 * animation_laserCannon;
		Rectangle value2 = default(Rectangle);
		((Rectangle)(ref value2))._002Ector(0, 0, 186, 84);
		value2.Y += 84 * animation_eyeCore;
		Rectangle value3 = default(Rectangle);
		((Rectangle)(ref value3))._002Ector(0, 0, 186, 84);
		value3.Y += 84 * animation_eyeCore2;
		if (npc.IsABestiaryIconDummy)
		{
			Vector2 vector = default(Vector2);
			((Vector2)(ref vector))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y + 9f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Dome", (AssetRequestMode)1).Value, vector - screenPos, (Rectangle?)npc.frame, Color.White * 0.9f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_LaserCannon", (AssetRequestMode)1).Value, vector - screenPos, (Rectangle?)value1, drawColor, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye0", (AssetRequestMode)1).Value, vector - screenPos, (Rectangle?)value2, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
			return;
		}
		if ((double)npc.life >= (double)npc.lifeMax * 0.25 || !tripleSpawn)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Dome", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.9f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_LaserCannon", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)value1, drawColor, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
		}
		if (npc.ai[2] >= 60f)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>("ThoriumMod/Textures/Sword_Indicator", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)null, Color.White, 0f, new Vector2(13f, 100f), 1f, (SpriteEffects)0, 0f);
		}
		if (tripleSpawnTimer > 0 && tripleSpawnTimer < 180)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Glow2", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
		}
		else
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Glow", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.4f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
		}
		if (NoMinions())
		{
			if (npc.ai[3] < 1f)
			{
				if (npc.ai[2] < 60f && npc.HasValidTarget)
				{
					Player player = Main.player[npc.target];
					if (((Entity)player).Center.Y < ((Entity)npc).Center.Y)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye0", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X < ((Entity)npc).Center.X - 150f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye1", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X < ((Entity)npc).Center.X - 40f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye2", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X > ((Entity)npc).Center.X + 40f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye4", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X > ((Entity)npc).Center.X + 150f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye5", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
					}
					else
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_Eye3", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)npc.frame, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
					}
				}
				else
				{
					spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_EyeBeam", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)value2, Color.White, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
				}
			}
			else
			{
				spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_EyeGraviton", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)value3, Color.White, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
			}
		}
		else
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_EyeWaiting", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)value2, Color.White * 0.85f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
		}
		if (tripleSpawnTimer > 0 && tripleSpawnTimer < 180)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_scouter + "_EyeWaiting", (AssetRequestMode)1).Value, ((Entity)npc).Center - screenPos, (Rectangle?)value2, Color.White * 1f, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_13e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2780: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1760: Unknown result type (might be due to invalid IL or missing references)
		//IL_176b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1885: Unknown result type (might be due to invalid IL or missing references)
		//IL_1890: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_2124: Unknown result type (might be due to invalid IL or missing references)
		//IL_2129: Unknown result type (might be due to invalid IL or missing references)
		//IL_212e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18db: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_190c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1912: Unknown result type (might be due to invalid IL or missing references)
		//IL_1914: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Unknown result type (might be due to invalid IL or missing references)
		//IL_191d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1937: Unknown result type (might be due to invalid IL or missing references)
		//IL_193d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1963: Unknown result type (might be due to invalid IL or missing references)
		//IL_1968: Unknown result type (might be due to invalid IL or missing references)
		//IL_196a: Unknown result type (might be due to invalid IL or missing references)
		//IL_196f: Unknown result type (might be due to invalid IL or missing references)
		//IL_197e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1988: Unknown result type (might be due to invalid IL or missing references)
		//IL_198d: Unknown result type (might be due to invalid IL or missing references)
		//IL_198f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1994: Unknown result type (might be due to invalid IL or missing references)
		//IL_199e: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_34bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3211: Unknown result type (might be due to invalid IL or missing references)
		//IL_3224: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c93: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_337b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3380: Unknown result type (might be due to invalid IL or missing references)
		//IL_3385: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_200c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3391: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_325e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3269: Unknown result type (might be due to invalid IL or missing references)
		//IL_3280: Unknown result type (might be due to invalid IL or missing references)
		//IL_3282: Unknown result type (might be due to invalid IL or missing references)
		//IL_3287: Unknown result type (might be due to invalid IL or missing references)
		//IL_328b: Unknown result type (might be due to invalid IL or missing references)
		//IL_328d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3294: Unknown result type (might be due to invalid IL or missing references)
		//IL_2199: Unknown result type (might be due to invalid IL or missing references)
		//IL_219e: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3531: Unknown result type (might be due to invalid IL or missing references)
		//IL_3536: Unknown result type (might be due to invalid IL or missing references)
		//IL_353d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3008: Unknown result type (might be due to invalid IL or missing references)
		//IL_304b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3056: Unknown result type (might be due to invalid IL or missing references)
		//IL_3099: Unknown result type (might be due to invalid IL or missing references)
		//IL_30a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_313b: Unknown result type (might be due to invalid IL or missing references)
		//IL_314c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0935: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2401: Unknown result type (might be due to invalid IL or missing references)
		//IL_2316: Unknown result type (might be due to invalid IL or missing references)
		//IL_2321: Unknown result type (might be due to invalid IL or missing references)
		//IL_2043: Unknown result type (might be due to invalid IL or missing references)
		//IL_2048: Unknown result type (might be due to invalid IL or missing references)
		//IL_204f: Unknown result type (might be due to invalid IL or missing references)
		//IL_378e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3799: Unknown result type (might be due to invalid IL or missing references)
		//IL_36ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_36b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_33db: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_344d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3452: Unknown result type (might be due to invalid IL or missing references)
		//IL_3459: Unknown result type (might be due to invalid IL or missing references)
		//IL_2429: Unknown result type (might be due to invalid IL or missing references)
		//IL_242e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1091: Unknown result type (might be due to invalid IL or missing references)
		//IL_1096: Unknown result type (might be due to invalid IL or missing references)
		//IL_2254: Unknown result type (might be due to invalid IL or missing references)
		//IL_2259: Unknown result type (might be due to invalid IL or missing references)
		//IL_2260: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_35f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_35f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_24cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2502: Unknown result type (might be due to invalid IL or missing references)
		//IL_250e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2544: Unknown result type (might be due to invalid IL or missing references)
		//IL_2553: Unknown result type (might be due to invalid IL or missing references)
		//IL_3858: Unknown result type (might be due to invalid IL or missing references)
		//IL_3867: Unknown result type (might be due to invalid IL or missing references)
		//IL_389a: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_38dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_38eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_259f: Unknown result type (might be due to invalid IL or missing references)
		//IL_25aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1128: Unknown result type (might be due to invalid IL or missing references)
		//IL_1137: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3937: Unknown result type (might be due to invalid IL or missing references)
		//IL_3942: Unknown result type (might be due to invalid IL or missing references)
		//IL_394e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3959: Unknown result type (might be due to invalid IL or missing references)
		//IL_1207: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Unknown result type (might be due to invalid IL or missing references)
		//IL_121e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1229: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2607: Unknown result type (might be due to invalid IL or missing references)
		//IL_260d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2635: Unknown result type (might be due to invalid IL or missing references)
		//IL_2640: Unknown result type (might be due to invalid IL or missing references)
		//IL_2650: Unknown result type (might be due to invalid IL or missing references)
		//IL_2656: Unknown result type (might be due to invalid IL or missing references)
		//IL_267e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2689: Unknown result type (might be due to invalid IL or missing references)
		//IL_2699: Unknown result type (might be due to invalid IL or missing references)
		//IL_269f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3966: Unknown result type (might be due to invalid IL or missing references)
		//IL_399f: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_39cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_39d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_39ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1275: Unknown result type (might be due to invalid IL or missing references)
		//IL_129d: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12be: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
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
			NPCHelper.BatAI(npc);
			Lighting.AddLight(((Entity)npc).Center, 0.25f, 0.15f, 0.3f);
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.3f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
			if (npc.ai[2] > 60f)
			{
				animation_laserCannonCount += 3;
			}
			else
			{
				animation_laserCannonCount++;
			}
			if (animation_laserCannonCount > 4)
			{
				animation_laserCannon++;
				if (animation_laserCannon >= 4)
				{
					animation_laserCannon = 0;
				}
				animation_laserCannonCount = 0;
			}
			animation_eyeCoreCount++;
			if (animation_eyeCoreCount > 2)
			{
				animation_eyeCore++;
				if (animation_eyeCore >= 8)
				{
					animation_eyeCore = 0;
				}
				animation_eyeCoreCount = 0;
			}
			animation_eyeCoreCount2++;
			if (animation_eyeCoreCount2 > 2)
			{
				animation_eyeCore2++;
				if (animation_eyeCore2 >= 12)
				{
					animation_eyeCore2 = 0;
				}
				animation_eyeCoreCount2 = 0;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				rage = 125;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				rage = 110;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				rage = 90;
			}
			if (npc.ai[2] < 60f)
			{
				if (((Entity)player).position.Y < ((Entity)npc).position.Y + 250f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.6f : 0.18f);
				}
				if (((Entity)player).position.Y > ((Entity)npc).position.Y + 250f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.6f : 0.18f);
				}
				((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -24f, 24f);
				if (((Entity)player).Center.X < ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.2f;
				}
				if (((Entity)player).Center.X > ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f;
				}
				((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -24f, 24f);
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.9)
			{
				npc.ai[2] += 1f;
				if (npc.ai[2] == 60f)
				{
					laserTarget = npc.target;
					npc.netUpdate = true;
					if (Main.netMode != 1)
					{
						SoundEngine.PlaySound(ref SoundID.Zombie67, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					}
					float num = 35f;
					for (int i = 0; (float)i < num; i++)
					{
						Vector2 vector = Vector2.UnitX * 0f;
						vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num)), default(Vector2)) * new Vector2(48f, 48f);
						vector = Utils.RotatedBy(vector, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
						int num3 = Dust.NewDust(((Entity)player).Center, 0, 0, 173, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num3].noGravity = true;
						Main.dust[num3].position = ((Entity)player).Center + vector;
						Main.dust[num3].velocity = -(((Entity)player).velocity * 0f + Utils.SafeNormalize(vector, Vector2.UnitY) * 8f);
					}
				}
				if (npc.ai[2] >= 60f)
				{
					npc.ai[0] = -60f;
					npc.ai[1] = -60f;
					npc.ai[3] = -60f;
					Player player2 = Main.player[laserTarget];
					if (((Entity)player2).position.Y < ((Entity)npc).position.Y + 165f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 5f : 0.65f);
					}
					if (((Entity)player2).position.Y > ((Entity)npc).position.Y + 165f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 5f : 0.65f);
					}
					if (((Entity)player2).Center.X < ((Entity)npc).Center.X)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 4f : 0.5f);
					}
					if (((Entity)player2).Center.X > ((Entity)npc).Center.X)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 4f : 0.5f);
					}
				}
				if (npc.ai[2] > 150f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
				}
				if (npc.ai[2] >= 180f)
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X - 7f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X - 3f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeam>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeamCheese>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X + 3f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X + 7f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.TargetClosest(true);
					npc.ai[2] = -420f;
					npc.netUpdate = true;
				}
			}
			else
			{
				npc.ai[2] = -60f;
			}
			if ((double)npc.life >= (double)npc.lifeMax * 0.6)
			{
				npc.ai[0] += 1f;
				if (!player.dead && npc.ai[0] >= 0f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 vector2 = default(Vector2);
						((Vector2)(ref vector2))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f);
						Vector2 vector3 = ((Entity)player).DirectionFrom(vector2);
						Projectile.NewProjectile(source_FromAI, vector2, vector3 * 18f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = -150 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.8)
			{
				npc.ai[3] += 1f;
				if (npc.ai[3] >= 60f)
				{
					if ((double)npc.life < (double)npc.lifeMax * 0.4)
					{
						npc.ai[1] -= 1f;
					}
					npc.ai[2] -= 1f;
					Vector2 vector4 = ((Entity)player).DirectionFrom(((Entity)npc).Center);
					if (!player.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center, vector4 * 6f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[3] = -300 + rage;
					}
					else
					{
						if (!player.dead && Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center, vector4 * 10f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[3] = -30f;
					}
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.6)
			{
				Vector2 vector5 = ((Entity)player).DirectionFrom(((Entity)npc).Center);
				npc.ai[0] += 1f;
				if (!player.dead && npc.ai[0] >= 30f && npc.ai[0] <= 60f && npc.ai[0] % 10f == 0f && Main.netMode != 1)
				{
					Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center, vector5 * 18f, ModContent.ProjectileType<Vaporize>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (npc.ai[0] == 50f && (double)npc.life > (double)npc.lifeMax * 0.25)
				{
					npc.ai[0] = -150 + rage;
				}
				if (!player.dead && npc.ai[0] >= 60f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center, vector5 * 18f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = -150 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				npc.ai[1] += 1f;
				if (!player.dead && npc.ai[1] > 120f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -8f, -5f), ModContent.ProjectileType<GravitonCharge>(), 30, 0f, Main.myPlayer, Utils.NextFloat(Main.rand, -1f, 1f), 0f, 0f);
					}
					npc.ai[1] = -240 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				tripleSpawnTimer++;
				if (tripleSpawnTimer % 30 == 0 && !tripleSpawn)
				{
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				}
				if (tripleSpawnTimer < 180 && !tripleSpawn)
				{
					((Entity)npc).velocity = Vector2.Zero;
					npc.dontTakeDamage = true;
					npc.behindTiles = true;
					npc.chaseable = false;
					npc.alpha = 75;
					npc.ai[0] = -60f;
					npc.ai[1] = -60f;
					npc.ai[2] = -60f;
					npc.ai[3] = -60f;
				}
				if (tripleSpawnTimer >= 180 && !tripleSpawn)
				{
					if (Main.netMode != 1)
					{
						NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X + 80, (int)((Entity)npc).Center.Y, ModContent.NPCType<CryoCore>(), 0, 0f, 0f, 0f, 0f, 255);
						NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 60, ModContent.NPCType<BioCore>(), 0, 0f, 0f, 0f, 0f, 255);
						NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X - 80, (int)((Entity)npc).Center.Y, ModContent.NPCType<PyroCore>(), 0, 0f, 0f, 0f, 0f, 255);
					}
					if (Main.netMode != 2)
					{
						SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						SoundEngine.PlaySound(ref SoundID.NPCHit44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int j = 0; j < 25; j++)
						{
							Dust.NewDustDirect(((Entity)npc).Center, 20, 20, 173, Utils.NextFloat(Main.rand, -15f, 15f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 2.5f).noGravity = true;
						}
						Gore.NewGore(source_FromAI, new Vector2(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 46f), ((Entity)npc).velocity, thorium.Find<ModGore>("StarScouterGore1").Type, npc.scale);
						Gore.NewGore(source_FromAI, new Vector2(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 46f), ((Entity)npc).velocity, thorium.Find<ModGore>("StarScouterGore2").Type, npc.scale);
					}
					tripleSpawn = true;
					npc.netUpdate = true;
					return false;
				}
				if (NoMinions())
				{
					npc.dontTakeDamage = false;
					npc.behindTiles = false;
					npc.chaseable = true;
					npc.alpha = 0;
					return false;
				}
				npc.dontTakeDamage = true;
				npc.behindTiles = true;
				npc.chaseable = false;
				npc.alpha = 75;
				npc.ai[0] = -60f;
				npc.ai[1] = -60f;
				npc.ai[2] = -60f;
				npc.ai[3] = -60f;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			NPCHelper.BatAI(npc);
			Lighting.AddLight(((Entity)npc).Center, 0.25f, 0.15f, 0.3f);
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player3 = Main.player[npc.target];
			if (!((Entity)player3).active || player3.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.3f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
			if (npc.ai[2] > 60f)
			{
				animation_laserCannonCount += 3;
			}
			else
			{
				animation_laserCannonCount++;
			}
			if (animation_laserCannonCount > 4)
			{
				animation_laserCannon++;
				if (animation_laserCannon >= 4)
				{
					animation_laserCannon = 0;
				}
				animation_laserCannonCount = 0;
			}
			animation_eyeCoreCount++;
			if (animation_eyeCoreCount > 2)
			{
				animation_eyeCore++;
				if (animation_eyeCore >= 8)
				{
					animation_eyeCore = 0;
				}
				animation_eyeCoreCount = 0;
			}
			animation_eyeCoreCount2++;
			if (animation_eyeCoreCount2 > 2)
			{
				animation_eyeCore2++;
				if (animation_eyeCore2 >= 12)
				{
					animation_eyeCore2 = 0;
				}
				animation_eyeCoreCount2 = 0;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				rage = 125;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				rage = 110;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				rage = 80;
			}
			if (npc.ai[2] < 60f)
			{
				if (((Entity)player3).position.Y < ((Entity)npc).position.Y + 250f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.8f : 0.09f);
				}
				if (((Entity)player3).position.Y > ((Entity)npc).position.Y + 250f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.8f : 0.09f);
				}
				((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
				if (((Entity)player3).Center.X < ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f;
				}
				if (((Entity)player3).Center.X > ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f;
				}
				((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -14f, 14f);
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.9)
			{
				npc.ai[2] += 1f;
				if (npc.ai[2] == 60f)
				{
					laserTarget = npc.target;
					npc.netUpdate = true;
					if (Main.netMode != 1)
					{
						SoundEngine.PlaySound(ref SoundID.Zombie67, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					}
					float num4 = 35f;
					for (int k = 0; (float)k < num4; k++)
					{
						Vector2 vector6 = Vector2.UnitX * 0f;
						vector6 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)k * ((float)Math.PI * 2f / num4)), default(Vector2)) * new Vector2(48f, 48f);
						vector6 = Utils.RotatedBy(vector6, (double)Utils.ToRotation(((Entity)player3).velocity), default(Vector2));
						int num5 = Dust.NewDust(((Entity)player3).Center, 0, 0, 173, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num5].noGravity = true;
						Main.dust[num5].position = ((Entity)player3).Center + vector6;
						Main.dust[num5].velocity = -(((Entity)player3).velocity * 0f + Utils.SafeNormalize(vector6, Vector2.UnitY) * 8f);
					}
				}
				if (npc.ai[2] >= 60f)
				{
					npc.ai[0] = -60f;
					npc.ai[1] = -60f;
					npc.ai[3] = -60f;
					Player player4 = Main.player[laserTarget];
					if (((Entity)player4).position.Y < ((Entity)npc).position.Y + 165f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 3f : 0.45f);
					}
					if (((Entity)player4).position.Y > ((Entity)npc).position.Y + 165f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 3f : 0.45f);
					}
					if (((Entity)player4).Center.X < ((Entity)npc).Center.X)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 2.5f : 0.35f);
					}
					if (((Entity)player4).Center.X > ((Entity)npc).Center.X)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 2.5f : 0.35f);
					}
				}
				if (npc.ai[2] > 150f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
				}
				if (npc.ai[2] >= 180f)
				{
					if (!player3.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X - 7f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X - 3f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeam>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeamCheese>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X + 3f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X + 7f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.TargetClosest(true);
					npc.ai[2] = -420f;
					npc.netUpdate = true;
				}
			}
			else
			{
				npc.ai[2] = -60f;
			}
			if ((double)npc.life >= (double)npc.lifeMax * 0.6)
			{
				npc.ai[0] += 1f;
				if (!player3.dead && npc.ai[0] >= 0f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 vector7 = default(Vector2);
						((Vector2)(ref vector7))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f);
						Vector2 vector8 = ((Entity)player3).DirectionFrom(vector7);
						Projectile.NewProjectile(source_FromAI2, vector7, vector8 * 10f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = -150 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.8)
			{
				npc.ai[3] += 1f;
				if (npc.ai[3] >= 60f)
				{
					if ((double)npc.life < (double)npc.lifeMax * 0.4)
					{
						npc.ai[1] -= 1f;
					}
					npc.ai[2] -= 1f;
					Vector2 vector9 = ((Entity)player3).DirectionFrom(((Entity)npc).Center);
					if (!player3.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center, vector9 * 6f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[3] = -300 + rage;
					}
					else
					{
						if (!player3.dead && Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center, vector9 * 10f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[3] = -30f;
					}
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.6)
			{
				Vector2 vector10 = ((Entity)player3).DirectionFrom(((Entity)npc).Center);
				npc.ai[0] += 1f;
				if (!player3.dead && npc.ai[0] >= 30f && npc.ai[0] <= 60f && npc.ai[0] % 10f == 0f && Main.netMode != 1)
				{
					Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center, vector10 * 10f, ModContent.ProjectileType<Vaporize>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (npc.ai[0] == 50f && (double)npc.life > (double)npc.lifeMax * 0.25)
				{
					npc.ai[0] = -150 + rage;
				}
				if (!player3.dead && npc.ai[0] >= 60f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center, vector10 * 10f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = -150 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				npc.ai[1] += 1f;
				if (!player3.dead && npc.ai[1] > 120f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -8f, -5f), ModContent.ProjectileType<GravitonCharge>(), 30, 0f, Main.myPlayer, Utils.NextFloat(Main.rand, -1f, 1f), 0f, 0f);
					}
					npc.ai[1] = -240 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				tripleSpawnTimer++;
				if (tripleSpawnTimer % 30 == 0 && !tripleSpawn)
				{
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				}
				if (tripleSpawnTimer < 180 && !tripleSpawn)
				{
					((Entity)npc).velocity = Vector2.Zero;
					npc.dontTakeDamage = true;
					npc.behindTiles = true;
					npc.chaseable = false;
					npc.alpha = 75;
					npc.ai[0] = -60f;
					npc.ai[1] = -60f;
					npc.ai[2] = -60f;
					npc.ai[3] = -60f;
				}
				if (tripleSpawnTimer >= 180 && !tripleSpawn)
				{
					if (Main.netMode != 1)
					{
						NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X + 80, (int)((Entity)npc).Center.Y, ModContent.NPCType<CryoCore>(), 0, 0f, 0f, 0f, 0f, 255);
						NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 60, ModContent.NPCType<BioCore>(), 0, 0f, 0f, 0f, 0f, 255);
						NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X - 80, (int)((Entity)npc).Center.Y, ModContent.NPCType<PyroCore>(), 0, 0f, 0f, 0f, 0f, 255);
					}
					if (Main.netMode != 2)
					{
						SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						SoundEngine.PlaySound(ref SoundID.NPCHit44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int l = 0; l < 25; l++)
						{
							Dust.NewDustDirect(((Entity)npc).Center, 20, 20, 173, Utils.NextFloat(Main.rand, -15f, 15f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 2.5f).noGravity = true;
						}
						Gore.NewGore(source_FromAI2, new Vector2(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 46f), ((Entity)npc).velocity, thorium.Find<ModGore>("StarScouterGore1").Type, npc.scale);
						Gore.NewGore(source_FromAI2, new Vector2(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 46f), ((Entity)npc).velocity, thorium.Find<ModGore>("StarScouterGore2").Type, npc.scale);
					}
					tripleSpawn = true;
					npc.netUpdate = true;
					return false;
				}
				if (NoMinions())
				{
					npc.dontTakeDamage = false;
					npc.behindTiles = false;
					npc.chaseable = true;
					npc.alpha = 0;
					return false;
				}
				npc.dontTakeDamage = true;
				npc.behindTiles = true;
				npc.chaseable = false;
				npc.alpha = 75;
				npc.ai[0] = -60f;
				npc.ai[1] = -60f;
				npc.ai[2] = -60f;
				npc.ai[3] = -60f;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			NPCHelper.BatAI(npc);
			Lighting.AddLight(((Entity)npc).Center, 0.25f, 0.15f, 0.3f);
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player5 = Main.player[npc.target];
			if (!((Entity)player5).active || player5.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.3f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			IEntitySource source_FromAI3 = ((Entity)npc).GetSource_FromAI((string)null);
			if (npc.ai[2] > 60f)
			{
				animation_laserCannonCount += 3;
			}
			else
			{
				animation_laserCannonCount++;
			}
			if (animation_laserCannonCount > 4)
			{
				animation_laserCannon++;
				if (animation_laserCannon >= 4)
				{
					animation_laserCannon = 0;
				}
				animation_laserCannonCount = 0;
			}
			animation_eyeCoreCount++;
			if (animation_eyeCoreCount > 2)
			{
				animation_eyeCore++;
				if (animation_eyeCore >= 8)
				{
					animation_eyeCore = 0;
				}
				animation_eyeCoreCount = 0;
			}
			animation_eyeCoreCount2++;
			if (animation_eyeCoreCount2 > 2)
			{
				animation_eyeCore2++;
				if (animation_eyeCore2 >= 12)
				{
					animation_eyeCore2 = 0;
				}
				animation_eyeCoreCount2 = 0;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				rage = 125;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				rage = 100;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				rage = 70;
			}
			if (npc.ai[2] < 60f)
			{
				if (((Entity)player5).position.Y < ((Entity)npc).position.Y + 250f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.8f : 0.09f);
				}
				if (((Entity)player5).position.Y > ((Entity)npc).position.Y + 250f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.8f : 0.09f);
				}
				((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
				if (((Entity)player5).Center.X < ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f;
				}
				if (((Entity)player5).Center.X > ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f;
				}
				((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -14f, 14f);
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.9)
			{
				npc.ai[2] += 1f;
				if (npc.ai[2] == 60f)
				{
					laserTarget = npc.target;
					npc.netUpdate = true;
					if (Main.netMode != 1)
					{
						SoundEngine.PlaySound(ref SoundID.Zombie67, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					}
					float num6 = 35f;
					for (int m = 0; (float)m < num6; m++)
					{
						Vector2 vector11 = Vector2.UnitX * 0f;
						vector11 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)m * ((float)Math.PI * 2f / num6)), default(Vector2)) * new Vector2(48f, 48f);
						vector11 = Utils.RotatedBy(vector11, (double)Utils.ToRotation(((Entity)player5).velocity), default(Vector2));
						int num7 = Dust.NewDust(((Entity)player5).Center, 0, 0, 173, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num7].noGravity = true;
						Main.dust[num7].position = ((Entity)player5).Center + vector11;
						Main.dust[num7].velocity = -(((Entity)player5).velocity * 0f + Utils.SafeNormalize(vector11, Vector2.UnitY) * 8f);
					}
				}
				if (npc.ai[2] >= 60f)
				{
					npc.ai[0] = -60f;
					npc.ai[1] = -60f;
					npc.ai[3] = -60f;
					Player player6 = Main.player[laserTarget];
					if (((Entity)player6).position.Y < ((Entity)npc).position.Y + 165f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 2.75f : 0.4f);
					}
					if (((Entity)player6).position.Y > ((Entity)npc).position.Y + 165f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 2.75f : 0.4f);
					}
					if (((Entity)player6).Center.X < ((Entity)npc).Center.X)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 2.25f : 0.3f);
					}
					if (((Entity)player6).Center.X > ((Entity)npc).Center.X)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 2.25f : 0.3f);
					}
				}
				if (npc.ai[2] > 150f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
				}
				if (npc.ai[2] >= 180f)
				{
					if (!player5.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X - 7f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X - 3f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeam>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeamCheese>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X + 3f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X + 7f, ((Entity)npc).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.TargetClosest(true);
					npc.ai[2] = -420f;
					npc.netUpdate = true;
				}
			}
			else
			{
				npc.ai[2] = -60f;
			}
			if ((double)npc.life >= (double)npc.lifeMax * 0.6)
			{
				npc.ai[0] += 1f;
				if (!player5.dead && npc.ai[0] >= 0f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player5).position, ((Entity)player5).width, ((Entity)player5).height))
				{
					if (Main.netMode != 1)
					{
						Vector2 vector12 = default(Vector2);
						((Vector2)(ref vector12))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f);
						Vector2 vector13 = ((Entity)player5).DirectionFrom(vector12);
						Projectile.NewProjectile(source_FromAI3, vector12, vector13 * 10f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = -150 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.8)
			{
				npc.ai[3] += 1f;
				if (npc.ai[3] >= 60f)
				{
					if ((double)npc.life < (double)npc.lifeMax * 0.4)
					{
						npc.ai[1] -= 1f;
					}
					npc.ai[2] -= 1f;
					Vector2 vector14 = ((Entity)player5).DirectionFrom(((Entity)npc).Center);
					if (!player5.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player5).position, ((Entity)player5).width, ((Entity)player5).height))
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center, vector14 * 6f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[3] = -300 + rage;
					}
					else
					{
						if (!player5.dead && Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center, vector14 * 10f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[3] = -30f;
					}
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.6)
			{
				Vector2 vector15 = ((Entity)player5).DirectionFrom(((Entity)npc).Center);
				npc.ai[0] += 1f;
				if (!player5.dead && npc.ai[0] >= 30f && npc.ai[0] <= 60f && npc.ai[0] % 10f == 0f && Main.netMode != 1)
				{
					Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center, vector15 * 10f, ModContent.ProjectileType<Vaporize>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (npc.ai[0] == 50f && (double)npc.life > (double)npc.lifeMax * 0.25)
				{
					npc.ai[0] = -150 + rage;
				}
				if (!player5.dead && npc.ai[0] >= 60f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center, vector15 * 10f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = -150 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				npc.ai[1] += 1f;
				if (!player5.dead && npc.ai[1] > 120f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -8f, -5f), ModContent.ProjectileType<GravitonCharge>(), 30, 0f, Main.myPlayer, Utils.NextFloat(Main.rand, -1f, 1f), 0f, 0f);
					}
					npc.ai[1] = -240 + rage;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				tripleSpawnTimer++;
				if (tripleSpawnTimer % 30 == 0 && !tripleSpawn)
				{
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				}
				if (tripleSpawnTimer < 180 && !tripleSpawn)
				{
					((Entity)npc).velocity = Vector2.Zero;
					npc.dontTakeDamage = true;
					npc.behindTiles = true;
					npc.chaseable = false;
					npc.alpha = 75;
					npc.ai[0] = -60f;
					npc.ai[1] = -60f;
					npc.ai[2] = -60f;
					npc.ai[3] = -60f;
				}
				if (tripleSpawnTimer >= 180 && !tripleSpawn)
				{
					if (Main.netMode != 1)
					{
						NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X + 80, (int)((Entity)npc).Center.Y, ModContent.NPCType<CryoCore>(), 0, 0f, 0f, 0f, 0f, 255);
						NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 60, ModContent.NPCType<BioCore>(), 0, 0f, 0f, 0f, 0f, 255);
						NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X - 80, (int)((Entity)npc).Center.Y, ModContent.NPCType<PyroCore>(), 0, 0f, 0f, 0f, 0f, 255);
					}
					if (Main.netMode != 2)
					{
						SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						SoundEngine.PlaySound(ref SoundID.NPCHit44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int n = 0; n < 25; n++)
						{
							Dust.NewDustDirect(((Entity)npc).Center, 20, 20, 173, Utils.NextFloat(Main.rand, -15f, 15f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 2.5f).noGravity = true;
						}
						Gore.NewGore(source_FromAI3, new Vector2(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 46f), ((Entity)npc).velocity, thorium.Find<ModGore>("StarScouterGore1").Type, npc.scale);
						Gore.NewGore(source_FromAI3, new Vector2(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 46f), ((Entity)npc).velocity, thorium.Find<ModGore>("StarScouterGore2").Type, npc.scale);
					}
					tripleSpawn = true;
					npc.netUpdate = true;
					return false;
				}
				if (NoMinions())
				{
					npc.dontTakeDamage = false;
					npc.behindTiles = false;
					npc.chaseable = true;
					npc.alpha = 0;
					return false;
				}
				npc.dontTakeDamage = true;
				npc.behindTiles = true;
				npc.chaseable = false;
				npc.alpha = 75;
				npc.ai[0] = -60f;
				npc.ai[1] = -60f;
				npc.ai[2] = -60f;
				npc.ai[3] = -60f;
			}
			return false;
		}
		return true;
	}
}
