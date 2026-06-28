using System.IO;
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
using Terraria.ModLoader.IO;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class BuriedChampionAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int phaseSwapTimer;

	public int counter;

	public int flux;

	public bool shift;

	public bool sideRight;

	public int shifted;

	public int angry;

	public int attackState;

	public bool strike;

	public bool charge;

	public bool charging;

	public int framecounter = 0;

	public override bool InstancePerEntity => true;

	public string Texture_champion => "ThoriumMod/NPCs/BossBuriedChampion/BuriedChampion";

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("BuriedChampion").Type;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter writer)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			BitsByte bitsByte = default(BitsByte);
			((BitsByte)(ref bitsByte))[0] = npc.aiStyle == -1;
			((BitsByte)(ref bitsByte))[1] = sideRight;
			((BitsByte)(ref bitsByte))[2] = strike;
			((BitsByte)(ref bitsByte))[3] = charge;
			((BitsByte)(ref bitsByte))[4] = charging;
			writer.Write(BitsByte.op_Implicit(bitsByte));
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader reader)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			BitsByte bitsByte = BitsByte.op_Implicit(reader.ReadByte());
			npc.aiStyle = (((BitsByte)(ref bitsByte))[0] ? (-1) : (-2));
			sideRight = ((BitsByte)(ref bitsByte))[1];
			strike = ((BitsByte)(ref bitsByte))[2];
			charge = ((BitsByte)(ref bitsByte))[3];
			charging = ((BitsByte)(ref bitsByte))[4];
		}
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion) && phaseSwapTimer > 0)
		{
			Texture2D value = ModContent.Request<Texture2D>(Texture_champion + "_Effect", (AssetRequestMode)1).Value;
			SpriteEffects spriteEffects = (SpriteEffects)(npc.spriteDirection >= 0);
			Vector2 vector = ((Entity)npc).Center - screenPos;
			Vector2 vector2 = default(Vector2);
			((Vector2)(ref vector2))._002Ector((float)(value.Width / 2), (float)(value.Height / 2 / Main.npcFrameCount[npc.type]));
			spriteBatch.Draw(value, vector, (Rectangle?)npc.frame, new Color(255, 255, 255, 50) * ((float)phaseSwapTimer * 0.025f), npc.rotation, vector2, npc.scale, spriteEffects, 0f);
		}
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			return;
		}
		if (strike)
		{
			framecounter++;
			if (framecounter > 6)
			{
				counter++;
				if (counter >= 14)
				{
					strike = false;
					counter = 0;
				}
				framecounter = 0;
			}
		}
		if (charge)
		{
			counter = 13;
		}
		if (attackState == 0 && !strike && !charge)
		{
			framecounter++;
			if (framecounter > 4)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				framecounter = 0;
			}
		}
		if (attackState == 1)
		{
			framecounter++;
			if (framecounter > 6)
			{
				counter++;
				if (counter >= 8)
				{
					counter = 4;
				}
				framecounter = 0;
			}
		}
		if (attackState == 2)
		{
			framecounter++;
			if (framecounter > 4)
			{
				counter++;
				if (counter >= 12)
				{
					counter = 8;
				}
				framecounter = 0;
			}
		}
		npc.frame.Y = counter * frameHeight;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_1881: Unknown result type (might be due to invalid IL or missing references)
		//IL_1886: Unknown result type (might be due to invalid IL or missing references)
		//IL_188b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f88: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4149: Unknown result type (might be due to invalid IL or missing references)
		//IL_4154: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_133e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1349: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1945: Unknown result type (might be due to invalid IL or missing references)
		//IL_1950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c41: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_33af: Unknown result type (might be due to invalid IL or missing references)
		//IL_3041: Unknown result type (might be due to invalid IL or missing references)
		//IL_304c: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2700: Unknown result type (might be due to invalid IL or missing references)
		//IL_2717: Unknown result type (might be due to invalid IL or missing references)
		//IL_2719: Unknown result type (might be due to invalid IL or missing references)
		//IL_2723: Unknown result type (might be due to invalid IL or missing references)
		//IL_2728: Unknown result type (might be due to invalid IL or missing references)
		//IL_261c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2628: Unknown result type (might be due to invalid IL or missing references)
		//IL_2633: Unknown result type (might be due to invalid IL or missing references)
		//IL_264a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2656: Unknown result type (might be due to invalid IL or missing references)
		//IL_2661: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_251f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2525: Unknown result type (might be due to invalid IL or missing references)
		//IL_2548: Unknown result type (might be due to invalid IL or missing references)
		//IL_2557: Unknown result type (might be due to invalid IL or missing references)
		//IL_258a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2599: Unknown result type (might be due to invalid IL or missing references)
		//IL_196b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1976: Unknown result type (might be due to invalid IL or missing references)
		//IL_1982: Unknown result type (might be due to invalid IL or missing references)
		//IL_198d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3067: Unknown result type (might be due to invalid IL or missing references)
		//IL_3072: Unknown result type (might be due to invalid IL or missing references)
		//IL_307e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3089: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1003: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_1027: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_33bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3203: Unknown result type (might be due to invalid IL or missing references)
		//IL_321a: Unknown result type (might be due to invalid IL or missing references)
		//IL_321c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3226: Unknown result type (might be due to invalid IL or missing references)
		//IL_322b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_344e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3459: Unknown result type (might be due to invalid IL or missing references)
		//IL_313b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3141: Unknown result type (might be due to invalid IL or missing references)
		//IL_3146: Unknown result type (might be due to invalid IL or missing references)
		//IL_3170: Unknown result type (might be due to invalid IL or missing references)
		//IL_3176: Unknown result type (might be due to invalid IL or missing references)
		//IL_3191: Unknown result type (might be due to invalid IL or missing references)
		//IL_319b: Unknown result type (might be due to invalid IL or missing references)
		//IL_31a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3474: Unknown result type (might be due to invalid IL or missing references)
		//IL_347f: Unknown result type (might be due to invalid IL or missing references)
		//IL_348b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3496: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb9: Expected O, but got Unknown
		//IL_10b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1109: Unknown result type (might be due to invalid IL or missing references)
		//IL_110e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3568: Unknown result type (might be due to invalid IL or missing references)
		//IL_3574: Unknown result type (might be due to invalid IL or missing references)
		//IL_358b: Unknown result type (might be due to invalid IL or missing references)
		//IL_358d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3597: Unknown result type (might be due to invalid IL or missing references)
		//IL_359c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3280: Unknown result type (might be due to invalid IL or missing references)
		//IL_3287: Unknown result type (might be due to invalid IL or missing references)
		//IL_328c: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b5: Expected O, but got Unknown
		//IL_2dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		//IL_4583: Unknown result type (might be due to invalid IL or missing references)
		//IL_458e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2def: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2900: Unknown result type (might be due to invalid IL or missing references)
		//IL_2932: Unknown result type (might be due to invalid IL or missing references)
		//IL_2938: Unknown result type (might be due to invalid IL or missing references)
		//IL_296d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2978: Unknown result type (might be due to invalid IL or missing references)
		//IL_2981: Unknown result type (might be due to invalid IL or missing references)
		//IL_298d: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29af: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16df: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_400d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4013: Unknown result type (might be due to invalid IL or missing references)
		//IL_4067: Unknown result type (might be due to invalid IL or missing references)
		//IL_4072: Unknown result type (might be due to invalid IL or missing references)
		//IL_407b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4087: Unknown result type (might be due to invalid IL or missing references)
		//IL_409d: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35db: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_201d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2028: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1240: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_127b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_128f: Unknown result type (might be due to invalid IL or missing references)
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3604: Unknown result type (might be due to invalid IL or missing references)
		//IL_3641: Unknown result type (might be due to invalid IL or missing references)
		//IL_364c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3689: Unknown result type (might be due to invalid IL or missing references)
		//IL_3694: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_36dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3719: Unknown result type (might be due to invalid IL or missing references)
		//IL_3724: Unknown result type (might be due to invalid IL or missing references)
		//IL_2091: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_378d: Unknown result type (might be due to invalid IL or missing references)
		//IL_37a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_37e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_219f: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_212f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_382b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3831: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_2216: Unknown result type (might be due to invalid IL or missing references)
		//IL_2226: Unknown result type (might be due to invalid IL or missing references)
		//IL_222f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2239: Unknown result type (might be due to invalid IL or missing references)
		//IL_2241: Unknown result type (might be due to invalid IL or missing references)
		//IL_224e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_3935: Unknown result type (might be due to invalid IL or missing references)
		//IL_3968: Unknown result type (might be due to invalid IL or missing references)
		//IL_396e: Unknown result type (might be due to invalid IL or missing references)
		//IL_39be: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2349: Unknown result type (might be due to invalid IL or missing references)
		//IL_237c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2382: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_23be: Unknown result type (might be due to invalid IL or missing references)
		//IL_39ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_39fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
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
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
			}
			if (phaseSwapTimer > 0)
			{
				((Entity)npc).velocity.X = 0f;
				((Entity)npc).velocity.Y = 0f;
				phaseSwapTimer--;
				return false;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			if (npc.aiStyle == -1)
			{
				npc.ai[1] -= 1f;
			}
			npc.TargetClosest(true);
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.5f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
				}
				return false;
			}
			IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
			Vector2 vector = ((Entity)npc).DirectionTo(((Entity)player).Center);
			if ((double)npc.life >= (double)npc.lifeMax * 0.66)
			{
				attackState = 0;
				if ((double)npc.life < (double)npc.lifeMax * 0.82)
				{
					angry = 25;
				}
				else
				{
					angry = 15;
				}
				if (npc.ai[0] == 80f)
				{
					counter = 12;
					strike = true;
				}
				if (!player.dead && npc.ai[0] >= 90f)
				{
					SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X) * 25f, 0f, ModContent.ProjectileType<BuriedShock>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = angry;
				}
				if (npc.ai[2] >= 360f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] = 0f;
					charge = true;
					charging = true;
					for (int i = 0; i < 3; i++)
					{
						int num = Dust.NewDust(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 57, 0f - (float)npc.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
						Dust dust = Main.dust[num];
						dust.velocity *= 0.2f;
						dust.noGravity = true;
					}
				}
				if (npc.ai[2] >= 420f)
				{
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector2 = default(Vector2);
					((Vector2)(ref vector2))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector2) * 35f;
					npc.netUpdate = true;
					npc.ai[2] = 0f;
				}
				if (npc.ai[3] >= 600f)
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile((IEntitySource)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player, (string)null), ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<BuriedDaggerSpawner>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[3] = 0f;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.66 && (double)npc.life > (double)npc.lifeMax * 0.33)
			{
				strike = false;
				charge = false;
				attackState = 1;
				if ((double)npc.life < (double)npc.lifeMax * 0.5)
				{
					angry = 30;
				}
				else
				{
					angry = 25;
				}
				if (shifted != 1)
				{
					counter = 4;
					npc.ai[0] = -60f;
					npc.ai[2] = 0f;
					npc.ai[3] = 0f;
					phaseSwapTimer = 120;
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					for (int j = 0; j < 20; j++)
					{
						Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
					}
					shifted = 1;
				}
				if (!player.dead && npc.ai[0] >= 60f)
				{
					SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X) * 25f, 0f, ModContent.ProjectileType<BuriedArrow>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = angry;
				}
				if (npc.ai[2] == 520f)
				{
					npc.ai[3] -= 120f;
				}
				if (npc.ai[2] >= 520f)
				{
					if (npc.ai[2] == 520f)
					{
						npc.netUpdate = true;
					}
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector3 = default(Vector2);
					((Vector2)(ref vector3))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector3) * 35f;
				}
				if (!player.dead && npc.ai[2] >= 540f)
				{
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 0f, -3.5f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[2] = 0f;
					npc.netUpdate = true;
				}
				if (!player.dead && npc.ai[3] >= 300f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					if (npc.ai[3] == 300f)
					{
						SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int k = 0; k < 10; k++)
						{
							Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
						}
					}
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] = 0f;
					if (npc.ai[3] >= 450f)
					{
						Vector2 direction = Utils.SafeNormalize(vector, Vector2.Zero);
						Vector2 perp = Utils.RotatedBy(direction, 0.7853981852531433, default(Vector2));
						float arrowoffsetAmount = 20f;
						SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int l = 0; l < 3; l++)
						{
							Vector2 spawnOffset = perp * ((float)(-1 + l) * arrowoffsetAmount);
							if (Main.netMode != 1)
							{
								Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X - 10f + spawnOffset.X, ((Entity)npc).Center.Y + spawnOffset.Y, vector.X * 25f, vector.Y * 25f, ModContent.ProjectileType<BuriedArrow>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						npc.ai[3] = -60f;
					}
					else if (npc.ai[3] == 360f || npc.ai[3] == 390f || npc.ai[3] == 420f)
					{
						int arrowtype = 113;
						float num3 = 1f;
						int num4 = ModContent.ProjectileType<BuriedArrowC>();
						if (npc.ai[3] == 390f)
						{
							arrowtype = 44;
							num4 = ModContent.ProjectileType<BuriedArrowP>();
						}
						else if (npc.ai[3] == 420f)
						{
							arrowtype = 6;
							num3 = 1.25f;
							num4 = ModContent.ProjectileType<BuriedArrowF>();
						}
						for (int m = 0; m < 8; m++)
						{
							int arrowdust = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, arrowtype, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 125, default(Color), num3);
							Main.dust[arrowdust].noGravity = true;
						}
						SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X - 10f, ((Entity)npc).Center.Y, vector.X * 25f, vector.Y * 25f, num4, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
				}
			}
			if ((double)npc.life <= (double)npc.lifeMax * 0.33)
			{
				npc.defense = 0;
				strike = false;
				charge = false;
				charging = false;
				attackState = 2;
				if (shifted != 2)
				{
					counter = 8;
					SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					npc.ai[0] = 0f;
					npc.ai[2] = 0f;
					npc.ai[3] = 0f;
					phaseSwapTimer = 120;
					for (int n = 0; n < 20; n++)
					{
						Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 15, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
					}
					NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X + 45, (int)((Entity)npc).Center.Y, ModContent.NPCType<FallenChampion2>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X - 45, (int)((Entity)npc).Center.Y, ModContent.NPCType<FallenChampion1>(), 0, 0f, 0f, 0f, 0f, 255);
					shifted = 2;
				}
				if (npc.ai[3] >= 85f)
				{
					SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X + (float)(Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X) * 10), ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X) * 25f, 0f, ModContent.ProjectileType<BuriedMagic>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[3] = 0f;
				}
				if (npc.ai[0] >= 580f)
				{
					npc.ai[3] = -60f;
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector4 = default(Vector2);
					((Vector2)(ref vector4))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector4) * 10f;
				}
				if (npc.ai[0] >= 600f)
				{
					npc.ai[0] = 0f;
				}
				if (npc.ai[2] > 300f)
				{
					npc.ai[3] = 0f;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					for (int num5 = 0; num5 < 1; num5++)
					{
						int num6 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, 0f, 0f, 100, default(Color), 1.25f);
						Main.dust[num6].noGravity = true;
						Dust obj = Main.dust[num6];
						obj.velocity *= 0.75f;
						int num7 = Main.rand.Next(-50, 51);
						int num8 = Main.rand.Next(-50, 51);
						Dust dust2 = Main.dust[num6];
						dust2.position.X = dust2.position.X + (float)num7;
						Dust dust3 = Main.dust[num6];
						dust3.position.Y = dust3.position.Y + (float)num8;
						Main.dust[num6].velocity.X = (0f - (float)num7) * 0.05f;
						Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.05f;
					}
				}
				if (npc.ai[2] == 360f || npc.ai[2] == 420f || npc.ai[2] == 480f)
				{
					for (int num9 = 0; num9 < 10; num9++)
					{
						int num10 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
						Main.dust[num10].noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					int num11 = NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y + 16, ModContent.NPCType<MagicalBurst>(), 0, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f, 0f, 255);
					if (num11 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, num11, 0f, 0f, 0f, 0, 0, 0);
					}
					if (npc.ai[2] == 480f)
					{
						npc.ai[2] = -300f;
					}
				}
			}
			npc.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X);
			if (!shift)
			{
				flux += 2;
			}
			else
			{
				flux -= 2;
			}
			if (flux > 120 && !shift)
			{
				shift = true;
			}
			if (flux <= -60)
			{
				shift = false;
			}
			if (((Entity)player).position.Y < ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.1f : 0.1f);
			}
			if (((Entity)player).position.Y > ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.1f : 0.1f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -32f, 32f);
			if (!charging)
			{
				npc.aiStyle = -1;
				charge = false;
				if (sideRight)
				{
					if (((Entity)player).position.X < ((Entity)npc).position.X + 375f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.5f : 0.1f);
					}
					if (((Entity)player).position.X > ((Entity)npc).position.X + 475f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.5f : 0.1f);
					}
				}
				else
				{
					if (((Entity)player).position.X > ((Entity)npc).position.X - 375f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.5f : 0.1f);
					}
					if (((Entity)player).position.X < ((Entity)npc).position.X - 475f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.5f : 0.1f);
					}
				}
				((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -32f, 32f);
				return false;
			}
			if (((Entity)player).Center.X < ((Entity)npc).Center.X - 250f || ((Entity)player).Center.X > ((Entity)npc).Center.X + 250f)
			{
				charging = false;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
			}
			if (phaseSwapTimer > 0)
			{
				((Entity)npc).velocity.X = 0f;
				((Entity)npc).velocity.Y = 0f;
				phaseSwapTimer--;
				return false;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			if (npc.aiStyle == -1)
			{
				npc.ai[1] -= 1f;
			}
			npc.TargetClosest(true);
			Player player2 = Main.player[npc.target];
			if (!((Entity)player2).active || player2.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.5f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
				}
				return false;
			}
			IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
			Vector2 vector5 = ((Entity)npc).DirectionTo(((Entity)player2).Center);
			if ((double)npc.life >= (double)npc.lifeMax * 0.66)
			{
				attackState = 0;
				if ((double)npc.life < (double)npc.lifeMax * 0.82)
				{
					angry = 25;
				}
				else
				{
					angry = 15;
				}
				if (npc.ai[0] == 80f)
				{
					counter = 12;
					strike = true;
				}
				if (!player2.dead && npc.ai[0] >= 90f)
				{
					SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X) * 13f, 0f, ModContent.ProjectileType<BuriedShock>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = angry;
				}
				if (npc.ai[2] >= 360f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] = 0f;
					charge = true;
					charging = true;
					for (int num12 = 0; num12 < 3; num12++)
					{
						int num13 = Dust.NewDust(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 57, 0f - (float)npc.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
						Dust dust4 = Main.dust[num13];
						dust4.velocity *= 0.2f;
						dust4.noGravity = true;
					}
				}
				if (npc.ai[2] >= 420f)
				{
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector6 = default(Vector2);
					((Vector2)(ref vector6))._002Ector(((Entity)player2).Center.X, ((Entity)player2).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector6) * 16f;
					npc.netUpdate = true;
					npc.ai[2] = 0f;
				}
				if (npc.ai[3] >= 600f)
				{
					if (!player2.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile((IEntitySource)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player2, (string)null), ((Entity)player2).Center, Vector2.Zero, ModContent.ProjectileType<BuriedDaggerSpawner>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[3] = 0f;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.66 && (double)npc.life > (double)npc.lifeMax * 0.33)
			{
				strike = false;
				charge = false;
				attackState = 1;
				if ((double)npc.life < (double)npc.lifeMax * 0.5)
				{
					angry = 30;
				}
				else
				{
					angry = 25;
				}
				if (shifted != 1)
				{
					counter = 4;
					npc.ai[0] = -60f;
					npc.ai[2] = 0f;
					npc.ai[3] = 0f;
					phaseSwapTimer = 120;
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					for (int num14 = 0; num14 < 20; num14++)
					{
						Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
					}
					shifted = 1;
				}
				if (!player2.dead && npc.ai[0] >= 60f)
				{
					SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X) * 9f, 0f, ModContent.ProjectileType<BuriedArrow>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = angry;
				}
				if (npc.ai[2] == 520f)
				{
					npc.ai[3] -= 120f;
				}
				if (npc.ai[2] >= 520f)
				{
					if (npc.ai[2] == 520f)
					{
						npc.netUpdate = true;
					}
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector7 = default(Vector2);
					((Vector2)(ref vector7))._002Ector(((Entity)player2).Center.X, ((Entity)player2).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector7) * 16f;
				}
				if (!player2.dead && npc.ai[2] >= 540f)
				{
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 0f, -3.5f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[2] = 0f;
					npc.netUpdate = true;
				}
				if (!player2.dead && npc.ai[3] >= 300f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
				{
					if (npc.ai[3] == 300f)
					{
						SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int num15 = 0; num15 < 10; num15++)
						{
							Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
						}
					}
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] = 0f;
					if (npc.ai[3] >= 450f)
					{
						Vector2 direction2 = Utils.SafeNormalize(vector5, Vector2.Zero);
						Vector2 perp2 = Utils.RotatedBy(direction2, 0.7853981852531433, default(Vector2));
						float arrowoffsetAmount2 = 20f;
						SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int num16 = 0; num16 < 3; num16++)
						{
							Vector2 spawnOffset2 = perp2 * ((float)(-1 + num16) * arrowoffsetAmount2);
							if (Main.netMode != 1)
							{
								Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X - 10f + spawnOffset2.X, ((Entity)npc).Center.Y + spawnOffset2.Y, vector5.X * 15f, vector5.Y * 15f, ModContent.ProjectileType<BuriedArrow>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						npc.ai[3] = -60f;
					}
					else if (npc.ai[3] == 360f || npc.ai[3] == 390f || npc.ai[3] == 420f)
					{
						int arrowtype2 = 113;
						float num17 = 1f;
						int num18 = ModContent.ProjectileType<BuriedArrowC>();
						if (npc.ai[3] == 390f)
						{
							arrowtype2 = 44;
							num18 = ModContent.ProjectileType<BuriedArrowP>();
						}
						else if (npc.ai[3] == 420f)
						{
							arrowtype2 = 6;
							num17 = 1.25f;
							num18 = ModContent.ProjectileType<BuriedArrowF>();
						}
						for (int num19 = 0; num19 < 8; num19++)
						{
							int arrowdust2 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, arrowtype2, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 125, default(Color), num17);
							Main.dust[arrowdust2].noGravity = true;
						}
						SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X - 10f, ((Entity)npc).Center.Y, vector5.X * 15f, vector5.Y * 15f, num18, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
				}
			}
			if ((double)npc.life <= (double)npc.lifeMax * 0.33)
			{
				npc.defense = 0;
				strike = false;
				charge = false;
				charging = false;
				attackState = 2;
				if (shifted != 2)
				{
					counter = 8;
					SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					npc.ai[0] = 0f;
					npc.ai[2] = 0f;
					npc.ai[3] = 0f;
					phaseSwapTimer = 120;
					for (int num20 = 0; num20 < 20; num20++)
					{
						Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 15, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
					}
					NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X + 45, (int)((Entity)npc).Center.Y, ModContent.NPCType<FallenChampion2>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X - 45, (int)((Entity)npc).Center.Y, ModContent.NPCType<FallenChampion1>(), 0, 0f, 0f, 0f, 0f, 255);
					shifted = 2;
				}
				if (npc.ai[3] >= 85f)
				{
					SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X + (float)(Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X) * 10), ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X) * 9f, 0f, ModContent.ProjectileType<BuriedMagic>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[3] = 0f;
				}
				if (npc.ai[0] >= 580f)
				{
					npc.ai[3] = -60f;
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector8 = default(Vector2);
					((Vector2)(ref vector8))._002Ector(((Entity)player2).Center.X, ((Entity)player2).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector8) * 10f;
				}
				if (npc.ai[0] >= 600f)
				{
					npc.ai[0] = 0f;
				}
				if (npc.ai[2] > 300f)
				{
					npc.ai[3] = 0f;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					for (int num21 = 0; num21 < 1; num21++)
					{
						int num22 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, 0f, 0f, 100, default(Color), 1.25f);
						Main.dust[num22].noGravity = true;
						Dust obj2 = Main.dust[num22];
						obj2.velocity *= 0.75f;
						int num23 = Main.rand.Next(-50, 51);
						int num24 = Main.rand.Next(-50, 51);
						Dust dust5 = Main.dust[num22];
						dust5.position.X = dust5.position.X + (float)num23;
						Dust dust6 = Main.dust[num22];
						dust6.position.Y = dust6.position.Y + (float)num24;
						Main.dust[num22].velocity.X = (0f - (float)num23) * 0.05f;
						Main.dust[num22].velocity.Y = (0f - (float)num24) * 0.05f;
					}
				}
				if (npc.ai[2] == 360f || npc.ai[2] == 420f || npc.ai[2] == 480f)
				{
					for (int num25 = 0; num25 < 10; num25++)
					{
						int num26 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
						Main.dust[num26].noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					int num27 = NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y + 16, ModContent.NPCType<MagicalBurst>(), 0, ((Entity)player2).Center.X, ((Entity)player2).Center.Y, 0f, 0f, 255);
					if (num27 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, num27, 0f, 0f, 0f, 0, 0, 0);
					}
					if (npc.ai[2] == 480f)
					{
						npc.ai[2] = -300f;
					}
				}
			}
			npc.spriteDirection = Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X);
			if (!shift)
			{
				flux += 2;
			}
			else
			{
				flux -= 2;
			}
			if (flux > 120 && !shift)
			{
				shift = true;
			}
			if (flux <= -60)
			{
				shift = false;
			}
			if (((Entity)player2).position.Y < ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.8f : 0.07f);
			}
			if (((Entity)player2).position.Y > ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.8f : 0.07f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
			if (!charging)
			{
				npc.aiStyle = -1;
				charge = false;
				if (sideRight)
				{
					if (((Entity)player2).position.X < ((Entity)npc).position.X + 375f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
					}
					if (((Entity)player2).position.X > ((Entity)npc).position.X + 475f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
					}
				}
				else
				{
					if (((Entity)player2).position.X > ((Entity)npc).position.X - 375f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
					}
					if (((Entity)player2).position.X < ((Entity)npc).position.X - 475f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
					}
				}
				((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -14f, 14f);
				return false;
			}
			if (((Entity)player2).Center.X < ((Entity)npc).Center.X - 250f || ((Entity)player2).Center.X > ((Entity)npc).Center.X + 250f)
			{
				charging = false;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
			}
			if (phaseSwapTimer > 0)
			{
				((Entity)npc).velocity.X = 0f;
				((Entity)npc).velocity.Y = 0f;
				phaseSwapTimer--;
				return false;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			if (npc.aiStyle == -1)
			{
				npc.ai[1] -= 1f;
			}
			npc.TargetClosest(true);
			Player player3 = Main.player[npc.target];
			if (!((Entity)player3).active || player3.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.5f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
				}
				return false;
			}
			IEntitySource source_FromAI3 = ((Entity)npc).GetSource_FromAI((string)null);
			Vector2 vector9 = ((Entity)npc).DirectionTo(((Entity)player3).Center);
			if ((double)npc.life >= (double)npc.lifeMax * 0.66)
			{
				attackState = 0;
				if ((double)npc.life < (double)npc.lifeMax * 0.82)
				{
					angry = 20;
				}
				else
				{
					angry = 5;
				}
				if (npc.ai[0] == 80f)
				{
					counter = 12;
					strike = true;
				}
				if (!player3.dead && npc.ai[0] >= 90f)
				{
					SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X) * 13f, 0f, ModContent.ProjectileType<BuriedShock>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = angry;
				}
				if (npc.ai[2] >= 360f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] = 0f;
					charge = true;
					charging = true;
					for (int num28 = 0; num28 < 3; num28++)
					{
						int num29 = Dust.NewDust(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 57, 0f - (float)npc.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
						Dust dust7 = Main.dust[num29];
						dust7.velocity *= 0.2f;
						dust7.noGravity = true;
					}
				}
				if (npc.ai[2] >= 420f)
				{
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector10 = default(Vector2);
					((Vector2)(ref vector10))._002Ector(((Entity)player3).Center.X, ((Entity)player3).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector10) * 16f;
					npc.netUpdate = true;
					npc.ai[2] = 0f;
				}
				if (npc.ai[3] >= 600f)
				{
					if (!player3.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile((IEntitySource)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player3, (string)null), ((Entity)player3).Center, Vector2.Zero, ModContent.ProjectileType<BuriedDaggerSpawner>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[3] = 0f;
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.66 && (double)npc.life > (double)npc.lifeMax * 0.33)
			{
				strike = false;
				charge = false;
				attackState = 1;
				if ((double)npc.life < (double)npc.lifeMax * 0.5)
				{
					angry = 28;
				}
				else
				{
					angry = 20;
				}
				if (shifted != 1)
				{
					counter = 4;
					npc.ai[0] = -60f;
					npc.ai[2] = 0f;
					npc.ai[3] = 0f;
					phaseSwapTimer = 120;
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					for (int num30 = 0; num30 < 20; num30++)
					{
						Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
					}
					shifted = 1;
				}
				if (!player3.dead && npc.ai[0] >= 60f)
				{
					SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X) * 9f, 0f, ModContent.ProjectileType<BuriedArrow>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[0] = angry;
				}
				if (npc.ai[2] == 520f)
				{
					npc.ai[3] -= 120f;
				}
				if (npc.ai[2] >= 520f)
				{
					if (npc.ai[2] == 520f)
					{
						npc.netUpdate = true;
					}
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector11 = default(Vector2);
					((Vector2)(ref vector11))._002Ector(((Entity)player3).Center.X, ((Entity)player3).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector11) * 14f;
				}
				if (!player3.dead && npc.ai[2] >= 540f)
				{
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 0f, -3.5f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[2] = 0f;
					npc.netUpdate = true;
				}
				if (!player3.dead && npc.ai[3] >= 300f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
				{
					if (npc.ai[3] == 300f)
					{
						SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						for (int num31 = 0; num31 < 10; num31++)
						{
							Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
						}
					}
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] = 0f;
					if (npc.ai[3] == 360f || npc.ai[3] == 390f || npc.ai[3] >= 420f)
					{
						int arrowtype3 = 113;
						float num32 = 1f;
						int num33 = ModContent.ProjectileType<BuriedArrowC>();
						if (npc.ai[3] == 390f)
						{
							arrowtype3 = 44;
							num33 = ModContent.ProjectileType<BuriedArrowP>();
						}
						else if (npc.ai[3] >= 420f)
						{
							arrowtype3 = 6;
							num32 = 1.25f;
							num33 = ModContent.ProjectileType<BuriedArrowF>();
							npc.ai[3] = -60f;
						}
						for (int num34 = 0; num34 < 8; num34++)
						{
							int arrowdust3 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, arrowtype3, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 125, default(Color), num32);
							Main.dust[arrowdust3].noGravity = true;
						}
						SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X - 10f, ((Entity)npc).Center.Y, vector9.X * 15f, vector9.Y * 15f, num33, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
				}
			}
			if ((double)npc.life <= (double)npc.lifeMax * 0.33)
			{
				npc.defense = 0;
				strike = false;
				charge = false;
				charging = false;
				attackState = 2;
				if (shifted != 2)
				{
					counter = 8;
					SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					npc.ai[0] = 0f;
					npc.ai[2] = 0f;
					npc.ai[3] = 0f;
					phaseSwapTimer = 120;
					for (int num35 = 0; num35 < 20; num35++)
					{
						Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 15, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
					}
					NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X + 45, (int)((Entity)npc).Center.Y, ModContent.NPCType<FallenChampion2>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X - 45, (int)((Entity)npc).Center.Y, ModContent.NPCType<FallenChampion1>(), 0, 0f, 0f, 0f, 0f, 255);
					shifted = 2;
				}
				if (npc.ai[3] >= 90f)
				{
					SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X + (float)(Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X) * 10), ((Entity)npc).Center.Y, (float)Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X) * 8.5f, 0f, ModContent.ProjectileType<BuriedMagic>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[3] = 0f;
				}
				if (npc.ai[0] >= 580f)
				{
					npc.ai[3] = -60f;
					npc.aiStyle = -2;
					sideRight = !sideRight;
					Vector2 vector12 = default(Vector2);
					((Vector2)(ref vector12))._002Ector(((Entity)player3).Center.X, ((Entity)player3).Center.Y - 350f);
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector12) * 10f;
				}
				if (npc.ai[0] >= 600f)
				{
					npc.ai[0] = 0f;
				}
				if (npc.ai[2] > 300f)
				{
					npc.ai[3] = 0f;
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0f;
					for (int num36 = 0; num36 < 1; num36++)
					{
						int num37 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, 0f, 0f, 100, default(Color), 1.25f);
						Main.dust[num37].noGravity = true;
						Dust obj3 = Main.dust[num37];
						obj3.velocity *= 0.75f;
						int num38 = Main.rand.Next(-50, 51);
						int num39 = Main.rand.Next(-50, 51);
						Dust dust8 = Main.dust[num37];
						dust8.position.X = dust8.position.X + (float)num38;
						Dust dust9 = Main.dust[num37];
						dust9.position.Y = dust9.position.Y + (float)num39;
						Main.dust[num37].velocity.X = (0f - (float)num38) * 0.05f;
						Main.dust[num37].velocity.Y = (0f - (float)num39) * 0.05f;
					}
				}
				if (npc.ai[2] == 360f || npc.ai[2] == 420f || npc.ai[2] == 480f)
				{
					for (int num40 = 0; num40 < 10; num40++)
					{
						int num41 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
						Main.dust[num41].noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					int num42 = NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y + 16, ModContent.NPCType<MagicalBurst>(), 0, ((Entity)player3).Center.X, ((Entity)player3).Center.Y, 0f, 0f, 255);
					if (num42 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, num42, 0f, 0f, 0f, 0, 0, 0);
					}
					if (npc.ai[2] == 480f)
					{
						npc.ai[2] = -300f;
					}
				}
			}
			npc.spriteDirection = Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X);
			if (!shift)
			{
				flux += 2;
			}
			else
			{
				flux -= 2;
			}
			if (flux > 120 && !shift)
			{
				shift = true;
			}
			if (flux <= -60)
			{
				shift = false;
			}
			if (((Entity)player3).position.Y < ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.8f : 0.07f);
			}
			if (((Entity)player3).position.Y > ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.8f : 0.07f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
			if (!charging)
			{
				npc.aiStyle = -1;
				charge = false;
				if (sideRight)
				{
					if (((Entity)player3).position.X < ((Entity)npc).position.X + 375f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
					}
					if (((Entity)player3).position.X > ((Entity)npc).position.X + 475f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
					}
				}
				else
				{
					if (((Entity)player3).position.X > ((Entity)npc).position.X - 375f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
					}
					if (((Entity)player3).position.X < ((Entity)npc).position.X - 475f + (float)(flux / 2))
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
					}
				}
				((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -14f, 14f);
				return false;
			}
			if (((Entity)player3).Center.X < ((Entity)npc).Center.X - 250f || ((Entity)player3).Center.X > ((Entity)npc).Center.X + 250f)
			{
				charging = false;
			}
			return false;
		}
		return true;
	}
}
