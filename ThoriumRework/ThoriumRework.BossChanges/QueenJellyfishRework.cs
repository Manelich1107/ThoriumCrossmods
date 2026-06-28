using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.Projectiles.Boss;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class QueenJellyfishRework : GlobalNPC
{
	internal static int JellyfishTrioTotalHealth = 0;

	public static int BubbleDamage = 12;

	public static int JellyfishDamage = 14;

	public static int WaveDamage = 13;

	public static int TorrentDamage = 25;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().jelly;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!(npc.ModNPC is QueenJellyfish) && !(npc.ModNPC is DistractingJellyfish) && !(npc.ModNPC is SpittingJellyfish))
		{
			return npc.ModNPC is ZealousJellyfish;
		}
		return true;
	}

	public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
	{
		if (ThoriumRework.Disabled)
		{
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		QueenJellyfish qj = (QueenJellyfish)(object)((modNPC is QueenJellyfish) ? modNPC : null);
		if (qj != null)
		{
			if (npc.IsABestiaryIconDummy)
			{
				qj.speed = 0.23561947f;
				npc.localAI[0] = (float)Math.PI * 3f / 8f;
				npc.localAI[1] = -(float)Math.PI / 8f;
				npc.localAI[2] = -(float)Math.PI / 10f;
				npc.localAI[3] = -0.47123894f;
			}
			else
			{
				qj.spawnType = 0;
				JellyfishTrioTotalHealth = 0;
			}
		}
		else
		{
			npc.lifeMax *= 5;
			npc.defense += 20;
			JellyfishTrioTotalHealth += npc.lifeMax;
		}
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is QueenJellyfish))
		{
			return;
		}
		BubbleDamage = 12;
		JellyfishDamage = 14;
		WaveDamage = 13;
		TorrentDamage = 25;
		Mod Calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
		{
			object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
			bool b2 = default(bool);
			int num;
			if (obj is bool)
			{
				b2 = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			if (((uint)num & (b2 ? 1u : 0u)) != 0)
			{
				BubbleDamage *= 3;
				JellyfishDamage *= 3;
				WaveDamage *= 3;
				TorrentDamage *= 4;
			}
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1398: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1404: Unknown result type (might be due to invalid IL or missing references)
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1091: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_104d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1054: Unknown result type (might be due to invalid IL or missing references)
		//IL_1059: Unknown result type (might be due to invalid IL or missing references)
		//IL_1064: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1169: Unknown result type (might be due to invalid IL or missing references)
		//IL_1173: Unknown result type (might be due to invalid IL or missing references)
		//IL_1178: Unknown result type (might be due to invalid IL or missing references)
		//IL_117e: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1583: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_175e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1761: Unknown result type (might be due to invalid IL or missing references)
		//IL_1766: Unknown result type (might be due to invalid IL or missing references)
		//IL_1770: Unknown result type (might be due to invalid IL or missing references)
		//IL_1775: Unknown result type (might be due to invalid IL or missing references)
		//IL_177a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1781: Unknown result type (might be due to invalid IL or missing references)
		//IL_178b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1790: Unknown result type (might be due to invalid IL or missing references)
		//IL_189d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1948: Unknown result type (might be due to invalid IL or missing references)
		//IL_1953: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_196e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1973: Unknown result type (might be due to invalid IL or missing references)
		//IL_1981: Unknown result type (might be due to invalid IL or missing references)
		//IL_1987: Unknown result type (might be due to invalid IL or missing references)
		//IL_1989: Unknown result type (might be due to invalid IL or missing references)
		//IL_1994: Unknown result type (might be due to invalid IL or missing references)
		//IL_199e: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_2093: Unknown result type (might be due to invalid IL or missing references)
		//IL_2098: Unknown result type (might be due to invalid IL or missing references)
		//IL_209b: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_20af: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2176: Unknown result type (might be due to invalid IL or missing references)
		//IL_217b: Unknown result type (might be due to invalid IL or missing references)
		//IL_217e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2183: Unknown result type (might be due to invalid IL or missing references)
		//IL_218d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2192: Unknown result type (might be due to invalid IL or missing references)
		//IL_2197: Unknown result type (might be due to invalid IL or missing references)
		//IL_219e: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_26dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_26e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2204: Unknown result type (might be due to invalid IL or missing references)
		//IL_220e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2213: Unknown result type (might be due to invalid IL or missing references)
		//IL_2218: Unknown result type (might be due to invalid IL or missing references)
		//IL_221f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2229: Unknown result type (might be due to invalid IL or missing references)
		//IL_222e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2247: Unknown result type (might be due to invalid IL or missing references)
		//IL_2251: Unknown result type (might be due to invalid IL or missing references)
		//IL_2256: Unknown result type (might be due to invalid IL or missing references)
		//IL_225b: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27da: Unknown result type (might be due to invalid IL or missing references)
		//IL_27df: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_228d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2292: Unknown result type (might be due to invalid IL or missing references)
		//IL_2295: Unknown result type (might be due to invalid IL or missing references)
		//IL_229a: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_22eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2301: Unknown result type (might be due to invalid IL or missing references)
		//IL_230b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2310: Unknown result type (might be due to invalid IL or missing references)
		//IL_270e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2718: Unknown result type (might be due to invalid IL or missing references)
		//IL_271d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2700: Unknown result type (might be due to invalid IL or missing references)
		//IL_2705: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2927: Unknown result type (might be due to invalid IL or missing references)
		//IL_292c: Unknown result type (might be due to invalid IL or missing references)
		//IL_292f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2934: Unknown result type (might be due to invalid IL or missing references)
		//IL_293e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2943: Unknown result type (might be due to invalid IL or missing references)
		//IL_2948: Unknown result type (might be due to invalid IL or missing references)
		//IL_294f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2959: Unknown result type (might be due to invalid IL or missing references)
		//IL_295e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2856: Unknown result type (might be due to invalid IL or missing references)
		//IL_287e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2888: Unknown result type (might be due to invalid IL or missing references)
		//IL_288d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2567: Unknown result type (might be due to invalid IL or missing references)
		//IL_256c: Unknown result type (might be due to invalid IL or missing references)
		//IL_256f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2574: Unknown result type (might be due to invalid IL or missing references)
		//IL_2583: Unknown result type (might be due to invalid IL or missing references)
		//IL_2588: Unknown result type (might be due to invalid IL or missing references)
		//IL_258d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2592: Unknown result type (might be due to invalid IL or missing references)
		//IL_2599: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_233a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2370: Unknown result type (might be due to invalid IL or missing references)
		//IL_237a: Unknown result type (might be due to invalid IL or missing references)
		//IL_237f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d39: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d43: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e91: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_36a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_36bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_36ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_36cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_244c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2469: Unknown result type (might be due to invalid IL or missing references)
		//IL_2477: Unknown result type (might be due to invalid IL or missing references)
		//IL_247d: Unknown result type (might be due to invalid IL or missing references)
		//IL_247f: Unknown result type (might be due to invalid IL or missing references)
		//IL_248a: Unknown result type (might be due to invalid IL or missing references)
		//IL_248f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2494: Unknown result type (might be due to invalid IL or missing references)
		//IL_24bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_3427: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_35f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2529: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3055: Unknown result type (might be due to invalid IL or missing references)
		//IL_3060: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_300c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3011: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_345d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3468: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_38b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_38bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_38cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_38d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_38da: Unknown result type (might be due to invalid IL or missing references)
		//IL_3737: Unknown result type (might be due to invalid IL or missing references)
		//IL_375f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3769: Unknown result type (might be due to invalid IL or missing references)
		//IL_376e: Unknown result type (might be due to invalid IL or missing references)
		//IL_485e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4868: Unknown result type (might be due to invalid IL or missing references)
		//IL_486d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_252e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2533: Unknown result type (might be due to invalid IL or missing references)
		//IL_253e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2522: Unknown result type (might be due to invalid IL or missing references)
		//IL_251b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_3953: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ca0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_4caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_51ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_51b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_51bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_52c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3224: Unknown result type (might be due to invalid IL or missing references)
		//IL_3229: Unknown result type (might be due to invalid IL or missing references)
		//IL_322c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3231: Unknown result type (might be due to invalid IL or missing references)
		//IL_323b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3240: Unknown result type (might be due to invalid IL or missing references)
		//IL_3245: Unknown result type (might be due to invalid IL or missing references)
		//IL_324c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3256: Unknown result type (might be due to invalid IL or missing references)
		//IL_325b: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_31fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_31ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_3962: Unknown result type (might be due to invalid IL or missing references)
		//IL_3806: Unknown result type (might be due to invalid IL or missing references)
		//IL_380c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3811: Unknown result type (might be due to invalid IL or missing references)
		//IL_481f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5560: Unknown result type (might be due to invalid IL or missing references)
		//IL_556a: Unknown result type (might be due to invalid IL or missing references)
		//IL_556f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5252: Unknown result type (might be due to invalid IL or missing references)
		//IL_525f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5264: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_320d: Unknown result type (might be due to invalid IL or missing references)
		//IL_320f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3214: Unknown result type (might be due to invalid IL or missing references)
		//IL_3486: Unknown result type (might be due to invalid IL or missing references)
		//IL_348b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3493: Unknown result type (might be due to invalid IL or missing references)
		//IL_349d: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_34af: Unknown result type (might be due to invalid IL or missing references)
		//IL_34b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_382d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3833: Unknown result type (might be due to invalid IL or missing references)
		//IL_3838: Unknown result type (might be due to invalid IL or missing references)
		//IL_529b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5273: Unknown result type (might be due to invalid IL or missing references)
		//IL_5280: Unknown result type (might be due to invalid IL or missing references)
		//IL_5285: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4325: Unknown result type (might be due to invalid IL or missing references)
		//IL_432a: Unknown result type (might be due to invalid IL or missing references)
		//IL_432d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4332: Unknown result type (might be due to invalid IL or missing references)
		//IL_433c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4341: Unknown result type (might be due to invalid IL or missing references)
		//IL_4346: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_477b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4780: Unknown result type (might be due to invalid IL or missing references)
		//IL_47b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f60: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f79: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_56bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_56c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_56cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_568f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5699: Unknown result type (might be due to invalid IL or missing references)
		//IL_569e: Unknown result type (might be due to invalid IL or missing references)
		//IL_546e: Unknown result type (might be due to invalid IL or missing references)
		//IL_39b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_39d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4652: Unknown result type (might be due to invalid IL or missing references)
		//IL_465d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4302: Unknown result type (might be due to invalid IL or missing references)
		//IL_430d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4215: Unknown result type (might be due to invalid IL or missing references)
		//IL_422a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4238: Unknown result type (might be due to invalid IL or missing references)
		//IL_423e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4240: Unknown result type (might be due to invalid IL or missing references)
		//IL_4245: Unknown result type (might be due to invalid IL or missing references)
		//IL_424a: Unknown result type (might be due to invalid IL or missing references)
		//IL_424d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4262: Unknown result type (might be due to invalid IL or missing references)
		//IL_4270: Unknown result type (might be due to invalid IL or missing references)
		//IL_4276: Unknown result type (might be due to invalid IL or missing references)
		//IL_4278: Unknown result type (might be due to invalid IL or missing references)
		//IL_427d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4282: Unknown result type (might be due to invalid IL or missing references)
		//IL_4287: Unknown result type (might be due to invalid IL or missing references)
		//IL_4291: Unknown result type (might be due to invalid IL or missing references)
		//IL_42aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_42dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_42e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_47ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_47d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_47da: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5008: Unknown result type (might be due to invalid IL or missing references)
		//IL_543d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5447: Unknown result type (might be due to invalid IL or missing references)
		//IL_544c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_50d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_50e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_50ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_50f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_50fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5966: Unknown result type (might be due to invalid IL or missing references)
		//IL_5970: Unknown result type (might be due to invalid IL or missing references)
		//IL_5975: Unknown result type (might be due to invalid IL or missing references)
		//IL_5856: Unknown result type (might be due to invalid IL or missing references)
		//IL_5860: Unknown result type (might be due to invalid IL or missing references)
		//IL_586f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5874: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c28: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5053: Unknown result type (might be due to invalid IL or missing references)
		//IL_5062: Unknown result type (might be due to invalid IL or missing references)
		//IL_5067: Unknown result type (might be due to invalid IL or missing references)
		//IL_506c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5076: Unknown result type (might be due to invalid IL or missing references)
		//IL_57df: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_55b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_55e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_55e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_55eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_455a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4571: Unknown result type (might be due to invalid IL or missing references)
		//IL_4585: Unknown result type (might be due to invalid IL or missing references)
		//IL_4468: Unknown result type (might be due to invalid IL or missing references)
		//IL_447c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4481: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_5146: Unknown result type (might be due to invalid IL or missing references)
		//IL_5155: Unknown result type (might be due to invalid IL or missing references)
		//IL_515a: Unknown result type (might be due to invalid IL or missing references)
		//IL_515f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5169: Unknown result type (might be due to invalid IL or missing references)
		//IL_58a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_58a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_58b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_58b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_58bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_45d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_45fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_460a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4593: Unknown result type (might be due to invalid IL or missing references)
		//IL_45aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_45be: Unknown result type (might be due to invalid IL or missing references)
		//IL_44bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_44dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4490: Unknown result type (might be due to invalid IL or missing references)
		//IL_44a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_44a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_5aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_5af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_30eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3109: Unknown result type (might be due to invalid IL or missing references)
		//IL_310e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3114: Unknown result type (might be due to invalid IL or missing references)
		//IL_3119: Unknown result type (might be due to invalid IL or missing references)
		//IL_312e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3136: Unknown result type (might be due to invalid IL or missing references)
		//IL_3181: Unknown result type (might be due to invalid IL or missing references)
		//IL_59ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_59fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a63: Unknown result type (might be due to invalid IL or missing references)
		bool masterMode = Main.masterMode;
		bool legendaryMode = Main.getGoodWorld;
		bool bossRush = false;
		Mod FargoSouls = default(Mod);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			object obj = FargoSouls.Call(new object[1] { "EternityMode" });
			bool em = default(bool);
			int num;
			if (obj is bool)
			{
				em = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			bool eternity = (byte)((uint)num & (em ? 1u : 0u)) != 0;
			if (ModContent.GetInstance<CompatConfig>().eternityModeOnly && !eternity)
			{
				return true;
			}
			masterMode = masterMode || eternity;
			bool num2 = legendaryMode;
			obj = FargoSouls.Call(new object[1] { "MasochistModeReal" });
			bool mm = default(bool);
			int num3;
			if (obj is bool)
			{
				mm = (bool)obj;
				num3 = 1;
			}
			else
			{
				num3 = 0;
			}
			legendaryMode = num2 | (((uint)num3 & (mm ? 1u : 0u)) != 0 && Main.masterMode);
		}
		Mod Calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
		{
			object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
			bool br = default(bool);
			int num4;
			if (obj is bool)
			{
				br = (bool)obj;
				num4 = 1;
			}
			else
			{
				num4 = 0;
			}
			bossRush = (byte)((uint)num4 & (br ? 1u : 0u)) != 0;
			masterMode |= bossRush || Calamity.Call(new object[2] { "GetDifficultyActive", "Revengeance" }) is bool;
			legendaryMode |= bossRush || Calamity.Call(new object[2] { "GetDifficultyActive", "Death" }) is bool;
		}
		Mod Infernum = default(Mod);
		if (ModLoader.TryGetMod("InfernumMode", ref Infernum))
		{
			object obj = Infernum.Call(new object[1] { "GetInfernumActive" });
			if (obj is bool)
			{
				if ((bool)obj)
				{
					masterMode = (legendaryMode = true);
				}
				else if (ModContent.GetInstance<CompatConfig>().infernumModeOnly)
				{
					return true;
				}
			}
		}
		float despawnDistanceMultiplier = ModContent.GetInstance<CompatConfig>().speedScale;
		if (npc.ModNPC is DistractingJellyfish)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
				{
					((Entity)npc).velocity.Y += 0.3f;
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					return false;
				}
			}
			float rotation = npc.rotation;
			float rotationSpeed = 0.1f;
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = Vector2.Normalize(targetPos - ((Entity)npc).Center);
			float num5 = npc.ai[0];
			if (num5 != 0f)
			{
				if (num5 == 1f)
				{
					if ((npc.ai[1] += 1f) > 120f)
					{
						npc.alpha = 0;
						npc.ai[1] = 0f;
						npc.ai[2] = Utils.ToRotation(shootDir) + Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f);
						npc.ai[3] = Main.rand.Next(120, 240);
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
					else
					{
						targetPos -= Utils.ToRotationVector2(npc.ai[2]) * npc.ai[3];
						((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.006f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
						rotation = ((Entity)npc).velocity.X / 45f;
					}
				}
			}
			else
			{
				if (npc.ai[1] == 0f)
				{
					if (Main.netMode != 1)
					{
						((Entity)npc).Center = new Vector2(((Entity)npc).Center.X, targetPos.Y + (float)Main.rand.Next(560, 640));
						while (Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
						{
							((Entity)npc).position.Y -= 1f;
						}
						npc.netUpdate = true;
					}
					npc.alpha = 255;
				}
				else
				{
					if (npc.alpha > 0)
					{
						npc.alpha -= 15;
					}
					((Entity)npc).velocity.Y = (0f - MathHelper.Lerp(32f, 0f, npc.ai[1] / 60f)) / despawnDistanceMultiplier;
				}
				if ((npc.ai[1] += 1f) > 60f)
				{
					npc.alpha = 0;
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					npc.ai[2] = Utils.ToRotation(shootDir) + Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.2f;
					npc.ai[3] = 160f;
					npc.TargetClosest(true);
					npc.netUpdate = true;
				}
			}
			if (rotation < 0f)
			{
				rotation += (float)Math.PI * 2f;
			}
			else if (rotation > (float)Math.PI * 2f)
			{
				rotation -= (float)Math.PI * 2f;
			}
			if (npc.rotation < rotation)
			{
				if (rotation - npc.rotation > (float)Math.PI)
				{
					npc.rotation -= rotationSpeed;
				}
				else
				{
					npc.rotation += rotationSpeed;
				}
			}
			else if (npc.rotation > rotation)
			{
				if (npc.rotation - rotation > (float)Math.PI)
				{
					npc.rotation += rotationSpeed;
				}
				else
				{
					npc.rotation -= rotationSpeed;
				}
			}
			if (npc.rotation > rotation - rotationSpeed && npc.rotation < rotation + rotationSpeed && npc.rotation != rotation)
			{
				npc.rotation = rotation;
			}
			if (npc.rotation < 0f)
			{
				npc.rotation += (float)Math.PI * 2f;
			}
			else if (npc.rotation > (float)Math.PI * 2f)
			{
				npc.rotation -= (float)Math.PI * 2f;
			}
			if (npc.rotation > rotation - rotationSpeed && npc.rotation < rotation + rotationSpeed && npc.rotation != rotation)
			{
				npc.rotation = rotation;
			}
		}
		else if (npc.ModNPC is SpittingJellyfish)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
				{
					((Entity)npc).velocity.Y += 0.3f;
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					return false;
				}
			}
			float rotation2 = npc.rotation;
			float rotationSpeed2 = 0.1f;
			Vector2 targetPos2 = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir2 = Vector2.Normalize(targetPos2 - ((Entity)npc).Center);
			npc.chaseable = !NPC.AnyNPCs(ModContent.NPCType<DistractingJellyfish>());
			float num5 = npc.ai[0];
			if (num5 != 0f)
			{
				if (num5 != 1f)
				{
					if (num5 == 2f)
					{
						if ((npc.ai[1] += 1f) > 60f)
						{
							npc.alpha = 0;
							npc.ai[0] -= 1f;
							npc.ai[1] = 0f;
							npc.ai[2] = ((!Utils.NextBool(Main.rand)) ? 1 : (-1));
							npc.TargetClosest(true);
							npc.netUpdate = true;
						}
						else
						{
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
							if (npc.ai[1] > 40f)
							{
								if (npc.ai[1] % 3f == 0f)
								{
									if (Main.netMode != 1)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.ToRotationVector2(npc.ai[2]) * 12f + Utils.NextVector2Circular(Main.rand, 3f, 3f), ModContent.ProjectileType<BubblePulse>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
									SoundEngine.PlaySound(ref SoundID.Item111, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
								}
								((Entity)npc).velocity = ((Entity)npc).velocity - Utils.ToRotationVector2(npc.ai[2]) / despawnDistanceMultiplier;
							}
							rotation2 = npc.ai[2] - (float)Math.PI / 2f;
						}
					}
				}
				else if ((npc.ai[1] += 1f) > 180f)
				{
					npc.alpha = 0;
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					npc.ai[2] = Utils.ToRotation(shootDir2);
					npc.TargetClosest(true);
					npc.netUpdate = true;
				}
				else
				{
					targetPos2.X -= ((npc.ai[2] == 0f) ? ((float)Math.Sign(shootDir2.X)) : npc.ai[2]) * 240f;
					targetPos2.Y -= 160f;
					((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos2 - ((Entity)npc).Center) * 0.003f;
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
					rotation2 = ((Entity)npc).velocity.X / 45f;
				}
			}
			else
			{
				if (npc.ai[1] == 0f)
				{
					if (Main.netMode != 1)
					{
						((Entity)npc).Center = new Vector2(((Entity)npc).Center.X, targetPos2.Y + (float)Main.rand.Next(560, 640));
						while (Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
						{
							((Entity)npc).position.Y -= 1f;
						}
						npc.netUpdate = true;
					}
					npc.alpha = 255;
				}
				else
				{
					if (npc.alpha > 0)
					{
						npc.alpha -= 15;
					}
					((Entity)npc).velocity.Y = (0f - MathHelper.Lerp(32f, 0f, npc.ai[1] / 60f)) / despawnDistanceMultiplier;
				}
				if ((npc.ai[1] += 1f) > 60f)
				{
					npc.alpha = 0;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					npc.ai[2] = Math.Sign(shootDir2.X);
					npc.TargetClosest(true);
					npc.netUpdate = true;
				}
			}
			if (rotation2 < 0f)
			{
				rotation2 += (float)Math.PI * 2f;
			}
			else if (rotation2 > (float)Math.PI * 2f)
			{
				rotation2 -= (float)Math.PI * 2f;
			}
			if (npc.rotation < rotation2)
			{
				if (rotation2 - npc.rotation > (float)Math.PI)
				{
					npc.rotation -= rotationSpeed2;
				}
				else
				{
					npc.rotation += rotationSpeed2;
				}
			}
			else if (npc.rotation > rotation2)
			{
				if (npc.rotation - rotation2 > (float)Math.PI)
				{
					npc.rotation += rotationSpeed2;
				}
				else
				{
					npc.rotation -= rotationSpeed2;
				}
			}
			if (npc.rotation > rotation2 - rotationSpeed2 && npc.rotation < rotation2 + rotationSpeed2 && npc.rotation != rotation2)
			{
				npc.rotation = rotation2;
			}
			if (npc.rotation < 0f)
			{
				npc.rotation += (float)Math.PI * 2f;
			}
			else if (npc.rotation > (float)Math.PI * 2f)
			{
				npc.rotation -= (float)Math.PI * 2f;
			}
			if (npc.rotation > rotation2 - rotationSpeed2 && npc.rotation < rotation2 + rotationSpeed2 && npc.rotation != rotation2)
			{
				npc.rotation = rotation2;
			}
		}
		else if (npc.ModNPC is ZealousJellyfish)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
				{
					((Entity)npc).velocity.Y += 0.3f;
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					return false;
				}
			}
			float rotation3 = npc.rotation;
			float rotationSpeed3 = 0.1f;
			Vector2 targetPos3 = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir3 = Vector2.Normalize(targetPos3 - ((Entity)npc).Center);
			npc.chaseable = !NPC.AnyNPCs(ModContent.NPCType<DistractingJellyfish>());
			float num5 = npc.ai[0];
			if (num5 != 0f)
			{
				if (num5 != 1f)
				{
					if (num5 == 2f)
					{
						if ((npc.ai[1] += 1f) > 20f)
						{
							npc.alpha = 0;
							npc.ai[0] -= 1f;
							npc.ai[1] = 0f;
							npc.TargetClosest(true);
							npc.netUpdate = true;
						}
						else
						{
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
							rotation3 = Utils.ToRotation(((Entity)npc).velocity) - (float)Math.PI / 2f;
						}
					}
				}
				else if ((npc.ai[1] += 1f) > 160f)
				{
					npc.alpha = 0;
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					((Entity)npc).velocity = shootDir3 * 16f;
					SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					npc.TargetClosest(true);
					npc.netUpdate = true;
				}
				else
				{
					targetPos3.X -= (float)Math.Sign(shootDir3.X) * 80f;
					targetPos3.Y -= 240f;
					((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos3 - ((Entity)npc).Center) * 0.003f;
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
					rotation3 = ((Entity)npc).velocity.X / 45f;
				}
			}
			else
			{
				if (npc.ai[1] == 0f)
				{
					if (Main.netMode != 1)
					{
						((Entity)npc).Center = new Vector2(((Entity)npc).Center.X, targetPos3.Y + (float)Main.rand.Next(560, 640));
						while (Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
						{
							((Entity)npc).position.Y -= 1f;
						}
						npc.netUpdate = true;
					}
					npc.alpha = 255;
				}
				else
				{
					if (npc.alpha > 0)
					{
						npc.alpha -= 15;
					}
					((Entity)npc).velocity.Y = (0f - MathHelper.Lerp(32f, 0f, npc.ai[1] / 60f)) / despawnDistanceMultiplier;
				}
				if ((npc.ai[1] += 1f) > 60f)
				{
					npc.alpha = 0;
					((Entity)npc).velocity.Y = 0f;
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					npc.TargetClosest(true);
					npc.netUpdate = true;
				}
			}
			if (rotation3 < 0f)
			{
				rotation3 += (float)Math.PI * 2f;
			}
			else if (rotation3 > (float)Math.PI * 2f)
			{
				rotation3 -= (float)Math.PI * 2f;
			}
			if (npc.rotation < rotation3)
			{
				if (rotation3 - npc.rotation > (float)Math.PI)
				{
					npc.rotation -= rotationSpeed3;
				}
				else
				{
					npc.rotation += rotationSpeed3;
				}
			}
			else if (npc.rotation > rotation3)
			{
				if (npc.rotation - rotation3 > (float)Math.PI)
				{
					npc.rotation += rotationSpeed3;
				}
				else
				{
					npc.rotation -= rotationSpeed3;
				}
			}
			if (npc.rotation > rotation3 - rotationSpeed3 && npc.rotation < rotation3 + rotationSpeed3 && npc.rotation != rotation3)
			{
				npc.rotation = rotation3;
			}
			if (npc.rotation < 0f)
			{
				npc.rotation += (float)Math.PI * 2f;
			}
			else if (npc.rotation > (float)Math.PI * 2f)
			{
				npc.rotation -= (float)Math.PI * 2f;
			}
			if (npc.rotation > rotation3 - rotationSpeed3 && npc.rotation < rotation3 + rotationSpeed3 && npc.rotation != rotation3)
			{
				npc.rotation = rotation3;
			}
		}
		else
		{
			ModNPC modNPC = npc.ModNPC;
			QueenJellyfish qj = (QueenJellyfish)(object)((modNPC is QueenJellyfish) ? modNPC : null);
			if (qj != null)
			{
				try
				{
					if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
					{
						npc.TargetClosest(true);
						if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
						{
							((Entity)npc).velocity.Y += 0.3f;
							if (npc.timeLeft > 20)
							{
								npc.timeLeft = 20;
							}
							return false;
						}
					}
					float rotation4 = npc.rotation;
					float rotationSpeed4 = 0.1f;
					Vector2 targetPos4 = ((Entity)Main.player[npc.target]).Center;
					Vector2 shootDir4 = Vector2.Normalize(targetPos4 - ((Entity)npc).Center);
					qj.counter = 0;
					qj.counting = 0;
					if ((double)npc.life < (double)npc.lifeMax * (Main.expertMode ? 0.66 : 0.33) && npc.ai[1] == 0f && npc.ai[0] < 6f)
					{
						npc.ai[0] = 6f;
						npc.ai[1] = 0f;
						npc.ai[2] = 0f;
						npc.ai[3] = 0f;
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
					else
					{
						float num5 = npc.ai[0];
						if (num5 != 0f)
						{
							if (num5 != 1f)
							{
								if (num5 != 2f)
								{
									if (num5 != 3f)
									{
										if (num5 != 4f)
										{
											if (num5 != 5.5f)
											{
												if (num5 != 5f)
												{
													if (num5 != 6f)
													{
														if (num5 != 7f)
														{
															if (num5 != 8f)
															{
																if (num5 != 9f)
																{
																	if (num5 != 10f)
																	{
																		if (num5 == 11f)
																		{
																			if (npc.ai[1] == 0f)
																			{
																				((Entity)npc).velocity.X *= -1f;
																				if (npc.ai[1] <= 280f)
																				{
																					for (int j = 0; j < 3200; j++)
																					{
																						if (Collision.SolidCollision(((Entity)npc).Center + new Vector2(0f, (float)j), 0, 0) || Collision.WetCollision(((Entity)npc).Center + new Vector2(0f, (float)j), 0, 0))
																						{
																							npc.ai[2] = ((Entity)npc).Center.Y + (float)j;
																							break;
																						}
																					}
																				}
																				if (qj.spawnType == 0)
																				{
																					qj.spawnType = Math.Sign(shootDir4.X);
																				}
																			}
																			if ((npc.ai[1] += 1f) > 360f)
																			{
																				npc.alpha = 0;
																				npc.ai[3] = npc.ai[0];
																				npc.ai[0] = 7f;
																				npc.ai[1] = 0f;
																				npc.ai[2] = 0f;
																				qj.whirlPoolTimer = 0;
																				npc.netUpdate = true;
																			}
																			else
																			{
																				if (npc.ai[1] < 60f)
																				{
																					float tentacle = (float)Math.Sin(npc.ai[1] / 30f * (float)Math.PI);
																					qj.speed = (-(float)Math.PI / 4f + tentacle * 0.01f) * (float)qj.spawnType;
																					npc.localAI[0] = (float)Math.PI / 8f + tentacle * 0.18f;
																					npc.localAI[1] = -(float)Math.PI / 16f + tentacle * -0.03f;
																					npc.localAI[2] = tentacle * -0.18f;
																					npc.localAI[3] = tentacle * 0.15f;
																					if (Math.Abs(tentacle) > 0.5f)
																					{
																						qj.counter = 1;
																					}
																					((Entity)npc).velocity.Y += 1f;
																					((Entity)npc).velocity.Y *= 0.96f;
																					for (int i = 0; i < 1000; i++)
																					{
																						if (!(((Entity)npc).Bottom.Y > npc.ai[2]))
																						{
																							break;
																						}
																						((Entity)npc).position.Y -= 1f;
																						((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
																						npc.ai[1] = 60f;
																					}
																					rotation4 = ((Entity)npc).velocity.X / 45f;
																				}
																				else if (npc.ai[1] > 340f)
																				{
																					float atkAdj = 1f - (npc.ai[1] - 340f) / 20f;
																					npc.localAI[0] = MathHelper.Lerp((float)Math.PI / 4f, 0f, atkAdj);
																					npc.localAI[1] = 0f - MathHelper.Lerp((float)Math.PI / 8f, MathHelper.ToRadians(60f), atkAdj);
																					npc.localAI[2] = 0f;
																					npc.localAI[3] = (0f - MathHelper.ToRadians(40f)) * atkAdj;
																					qj.speed = (float)Math.PI / 4f * (0f - MathHelper.Lerp(1f, 2.5f, atkAdj)) * (float)qj.spawnType;
																					rotation4 = ((Entity)npc).velocity.X / 45f;
																					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
																				}
																				else if (npc.ai[1] > 320f)
																				{
																					if (npc.ai[1] == 340f && Main.netMode != 2)
																					{
																						for (int k = 1; k <= 4; k++)
																						{
																							Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).BottomLeft + new Vector2((float)Main.rand.Next(((Entity)npc).width - 8), (float)Main.rand.Next(((Entity)npc).height / 2)), ((Entity)npc).velocity, ((ModType)qj).Mod.Find<ModGore>("QueenJellyfishWhirlpoolGore" + k).Type, 1f);
																						}
																					}
																					float atkAdj = 1f - (npc.ai[1] - 280f) / 60f;
																					npc.localAI[0] = -(float)Math.PI / 2f * atkAdj;
																					npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj;
																					qj.counter = (int)(atkAdj * 3f);
																					rotation4 = ((Entity)npc).velocity.X / 45f;
																					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
																				}
																				else if (npc.ai[1] < 80f)
																				{
																					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
																					float atkAdj = (npc.ai[1] - 60f) / 20f;
																					rotation4 = ((Entity)npc).velocity.X / 45f;
																					qj.speed = (float)Math.PI / 4f * (0f - MathHelper.Lerp(1f, 2.5f, atkAdj)) * (float)qj.spawnType;
																					npc.localAI[0] = MathHelper.Lerp((float)Math.PI / 8f, -(float)Math.PI / 2f, atkAdj);
																					npc.localAI[1] = 0f - MathHelper.Lerp((float)Math.PI / 16f, MathHelper.ToRadians(60f), atkAdj);
																					npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj;
																					npc.localAI[3] = (0f - MathHelper.ToRadians(40f)) * atkAdj;
																					qj.counter = (int)(atkAdj / 20f * 4f);
																				}
																				else if (npc.ai[1] < 104f)
																				{
																					if (npc.ai[1] == 80f)
																					{
																						if (++qj.whirlPoolTimer == 1)
																						{
																							SoundEngine.PlaySound(ref SoundID.Item84, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
																						}
																					}
																					float atkAdj = 1f - (npc.ai[1] - 80f) / 60f;
																					npc.localAI[0] = -(float)Math.PI / 2f * atkAdj;
																					npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj;
																					qj.counter = (int)(atkAdj * 3f);
																					rotation4 = ((Entity)npc).velocity.X / 45f;
																					((Entity)npc).velocity = Vector2.UnitY * -20f / ModContent.GetInstance<CompatConfig>().speedScale;
																					if (Main.netMode != 1 && npc.ai[1] % 2f == 0f)
																					{
																						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom + Vector2.UnitY * 40f, Vector2.Zero, ModContent.ProjectileType<QueenTorrent>(), TorrentDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																					}
																				}
																				else if (npc.ai[1] < 120f)
																				{
																					float atkAdj = 1f - (npc.ai[1] - 80f) / 60f;
																					npc.localAI[0] = -(float)Math.PI / 2f * atkAdj;
																					npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj;
																					qj.counter = (int)(atkAdj * 3f);
																					rotation4 = ((Entity)npc).velocity.X / 45f;
																					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
																				}
																				if (qj.whirlPoolTimer > 0)
																				{
																					qj.whirlPoolTimer++;
																					if (Main.netMode != 1 && qj.whirlPoolTimer <= (legendaryMode ? 140 : 160) && qj.whirlPoolTimer % (legendaryMode ? 20 : 40) == 0)
																					{
																						for (int l = -2; l <= 2; l++)
																						{
																							if (l != 0)
																							{
																								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), new Vector2(((Entity)npc).Center.X, npc.ai[2]), new Vector2((float)(Main.rand.Next(32) * l) + ((Math.Sign(targetPos4.X - ((Entity)npc).Center.X) == l) ? (Math.Abs(((Entity)Main.player[npc.target]).velocity.X) * (float)l) : 0f), (float)Main.rand.Next(12, 48)), ModContent.ProjectileType<DancingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, 0f, (float)Main.rand.Next(3), 0f);
																							}
																						}
																					}
																					if (Main.netMode != 1 && qj.whirlPoolTimer % 60 == 0)
																					{
																						for (int m = -1; m <= 1; m += 2)
																						{
																							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), new Vector2(((Entity)npc).Center.X + (float)(m * 80), npc.ai[2] - 35f), Vector2.UnitX * (float)m * 4f, ModContent.ProjectileType<HighTide>(), WaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																						}
																					}
																				}
																				if (qj.whirlPoolTimer > 180)
																				{
																					qj.whirlPoolTimer = 0;
																				}
																			}
																		}
																	}
																	else
																	{
																		if (npc.ai[1] == 0f && qj.spawnType == 0)
																		{
																			qj.spawnType = Math.Sign(shootDir4.X);
																		}
																		if ((npc.ai[1] += 1f) > 180f)
																		{
																			npc.alpha = 0;
																			npc.ai[3] = npc.ai[0];
																			npc.ai[0] = 7f;
																			npc.ai[1] = 0f;
																			npc.ai[2] = 0f;
																			npc.netUpdate = true;
																		}
																		else
																		{
																			if (npc.ai[1] < 20f)
																			{
																				qj.speed = (float)qj.spawnType * MathHelper.Lerp(-(float)Math.PI / 4f, (float)Math.PI / 20f, npc.ai[1] / 20f);
																				npc.localAI[0] = (float)Math.PI / 8f + (float)Math.PI / 4f * npc.ai[1] / 20f;
																				npc.localAI[1] = 0f - ((float)Math.PI / 16f + (float)Math.PI / 4f * npc.ai[1] / 20f * 0.25f);
																			}
																			else if (npc.ai[1] > 160f)
																			{
																				qj.speed = (float)qj.spawnType * (-(float)Math.PI / 4f) * (npc.ai[1] - 160f) / 20f;
																				npc.localAI[0] = (float)Math.PI / 4f * MathHelper.Lerp(3f, 0.5f, (npc.ai[1] - 160f) / 20f);
																				npc.localAI[1] = -(float)Math.PI / 4f * MathHelper.Lerp(1f, 0.25f, (npc.ai[1] - 160f) / 20f);
																			}
																			else if (npc.ai[1] < 40f)
																			{
																				qj.speed = (float)qj.spawnType * MathHelper.Lerp((float)Math.PI / 20f, 0f, (npc.ai[1] - 20f) / 20f);
																				npc.localAI[0] = (float)Math.PI / 4f * MathHelper.Lerp(1.5f, 3f, (npc.ai[1] - 20f) / 20f);
																				npc.localAI[1] = -(float)Math.PI / 4f * MathHelper.Lerp(0.5f, 1f, (npc.ai[1] - 20f) / 20f);
																			}
																			else if (Main.netMode != 1)
																			{
																				if (npc.ai[1] == 40f)
																				{
																					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Vector2.UnitY * 500f, Vector2.UnitY * -10f, ModContent.ProjectileType<JammingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, (float)(npc.target + 1), (float)Main.rand.Next(3), bossRush ? 0.5f : 0.1f);
																				}
																				else if (npc.ai[1] == 60f)
																				{
																					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + new Vector2(80f, 580f), Vector2.UnitY * -10f, ModContent.ProjectileType<JammingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, (float)(npc.target + 1), (float)Main.rand.Next(3), bossRush ? 0.5f : 0.1f);
																					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + new Vector2(-80f, 580f), Vector2.UnitY * -10f, ModContent.ProjectileType<JammingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, (float)(npc.target + 1), (float)Main.rand.Next(3), bossRush ? 0.5f : 0.1f);
																				}
																				else if (npc.ai[1] == 80f)
																				{
																					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + new Vector2(160f, 660f), Vector2.UnitY * -10f, ModContent.ProjectileType<JammingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, (float)(npc.target + 1), (float)Main.rand.Next(3), bossRush ? 0.5f : 0.1f);
																					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + new Vector2(-160f, 660f), Vector2.UnitY * -10f, ModContent.ProjectileType<JammingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, (float)(npc.target + 1), (float)Main.rand.Next(3), bossRush ? 0.5f : 0.1f);
																				}
																			}
																			((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
																			rotation4 = ((Entity)npc).velocity.X / 45f;
																			float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
																			npc.localAI[2] = tentacle * -0.12f;
																			npc.localAI[3] = tentacle * 0.12f;
																		}
																	}
																}
																else
																{
																	if (npc.ai[1] == 0f && qj.spawnType == 0)
																	{
																		qj.spawnType = Math.Sign(shootDir4.X);
																	}
																	if ((npc.ai[1] += 1f) > 40f)
																	{
																		npc.alpha = 0;
																		npc.ai[3] = npc.ai[0];
																		npc.ai[0] = 7f;
																		npc.ai[1] = 0f;
																		npc.ai[2] = 0f;
																		npc.netUpdate = true;
																	}
																	else
																	{
																		if (npc.ai[1] < 20f)
																		{
																			npc.localAI[0] = -(float)Math.PI / 2f * npc.ai[1] / 20f;
																			npc.localAI[1] = 0f;
																			npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * npc.ai[1] / 20f;
																			npc.localAI[3] = 0f - MathHelper.ToRadians(npc.ai[1]);
																			qj.speed = MathHelper.SmoothStep(-(float)Math.PI / 4f, (float)Math.PI * 2f, npc.ai[1] / 20f) * (float)qj.spawnType;
																			if (!legendaryMode)
																			{
																				((Entity)npc).velocity = ((Entity)npc).velocity * (1f - npc.ai[1] / 20f);
																			}
																		}
																		else if (npc.ai[1] == 20f)
																		{
																			npc.ai[2] = qj.spawnType;
																			qj.spawnType = 0;
																			qj.speed = (float)Math.PI * npc.ai[2];
																		}
																		else
																		{
																			qj.spawnType = -(int)npc.ai[2];
																			float atkAdj = 1f - (npc.ai[1] - 20f) / 20f;
																			npc.localAI[0] = -(float)Math.PI / 2f * atkAdj;
																			npc.localAI[1] = 0f;
																			npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj;
																			npc.localAI[3] = 0f - MathHelper.ToRadians(30f * atkAdj);
																			qj.speed = MathHelper.SmoothStep(-(float)Math.PI / 4f, (float)Math.PI * 2f, atkAdj) * (float)qj.spawnType;
																		}
																		if (npc.ai[1] > 1f && ((npc.ai[1] > 20f) ? (npc.ai[1] % 2f == 0f) : (npc.ai[1] % 2f != 0f)) && npc.ai[1] != 20f && npc.ai[1] < 39f)
																		{
																			Vector2 tentaclePos = ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(30 * qj.spawnType), 40f), (double)npc.rotation, default(Vector2)) * npc.scale;
																			tentaclePos = DrawTentacles(npc, null, tentaclePos, Color.Transparent, null, (0f - npc.localAI[0]) * (float)qj.spawnType, 1f, npc.localAI[1] * (float)qj.spawnType);
																			shootDir4 = Utils.RotatedBy(Vector2.UnitY, (double)qj.speed, default(Vector2));
																			if (Main.netMode != 1)
																			{
																				Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), tentaclePos - shootDir4 * 44f, -shootDir4, ModContent.ProjectileType<HighTideWave>(), WaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																			}
																			SoundStyle val = ((npc.ai[1] % 4f == 0f) ? SoundID.Item20 : SoundID.Item1);
																			SoundEngine.PlaySound(ref val, (Vector2?)tentaclePos, (SoundUpdateCallback)null);
																		}
																		((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
																		rotation4 = ((Entity)npc).velocity.X / 45f;
																	}
																}
															}
															else
															{
																if (npc.ai[1] == 0f && qj.spawnType == 0)
																{
																	qj.spawnType = Math.Sign(shootDir4.X);
																}
																if ((npc.ai[1] += 1f) > 360f)
																{
																	npc.alpha = 0;
																	npc.ai[3] = npc.ai[0];
																	npc.ai[0] = 7f;
																	npc.ai[1] = 0f;
																	npc.ai[2] = 0f;
																	npc.netUpdate = true;
																}
																else
																{
																	if (npc.ai[1] < 20f)
																	{
																		qj.speed = (float)qj.spawnType * MathHelper.Lerp(-(float)Math.PI / 4f, (float)Math.PI / 20f, npc.ai[1] / 20f);
																		npc.localAI[0] = (float)Math.PI / 8f + (float)Math.PI / 4f * npc.ai[1] / 20f;
																		npc.localAI[1] = 0f - ((float)Math.PI / 16f + (float)Math.PI / 4f * npc.ai[1] / 20f * 0.25f);
																	}
																	else if (npc.ai[1] > 350f)
																	{
																		qj.speed = (float)qj.spawnType * (-(float)Math.PI / 4f) * (npc.ai[1] - 350f) / 10f;
																		npc.localAI[0] = (float)Math.PI / 4f * MathHelper.Lerp(3f, 0.5f, (npc.ai[1] - 350f) / 10f);
																		npc.localAI[1] = -(float)Math.PI / 4f * MathHelper.Lerp(1f, 0.25f, (npc.ai[1] - 350f) / 10f);
																	}
																	else if (npc.ai[1] < 120f)
																	{
																		float lerper = (legendaryMode ? 20f : (masterMode ? 40f : 60f));
																		float atkAdj = npc.ai[1] % lerper;
																		if (npc.ai[1] > lerper)
																		{
																			lerper = (float)Math.PI / 4f * (float)Math.Abs(Math.Sin(atkAdj / lerper * (float)Math.PI)) * npc.ai[2];
																			qj.speed = (float)qj.spawnType * (lerper + (float)Math.PI / 20f);
																			npc.localAI[0] = (float)Math.PI * 3f / 8f - lerper;
																		}
																		if (atkAdj == 0f)
																		{
																			npc.ai[2] = Math.Sign(shootDir4.X) * qj.spawnType;
																			if (Main.netMode != 1)
																			{
																				Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(88 * qj.spawnType), 8f), (double)npc.rotation, default(Vector2)), Vector2.Normalize(targetPos4 - (((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(88 * qj.spawnType), 8f), (double)npc.rotation, default(Vector2)))) * 10f, ModContent.ProjectileType<JellyfishShock>(), JellyfishDamage, 0f, Main.myPlayer, Utils.ToRotation(targetPos4 - (((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(88 * qj.spawnType), 8f), (double)npc.rotation, default(Vector2)))), 0f, 0f);
																			}
																			SoundEngine.PlaySound(ref SoundID.Item93, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
																		}
																		targetPos4.Y -= 240f;
																		((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.002f;
																	}
																	else if (npc.ai[1] > 120f && npc.ai[1] < 140f)
																	{
																		qj.speed = (float)qj.spawnType * MathHelper.Lerp((float)Math.PI / 20f, 0f, (npc.ai[1] - 120f) / 20f);
																		npc.localAI[0] = (float)Math.PI / 4f * MathHelper.Lerp(1.5f, 3f, (npc.ai[1] - 120f) / 20f);
																		npc.localAI[1] = -(float)Math.PI / 4f * MathHelper.Lerp(0.5f, 1f, (npc.ai[1] - 120f) / 20f);
																	}
																	else if (npc.ai[1] % 70f == 0f)
																	{
																		if (npc.ai[1] <= 280f)
																		{
																			int xOffset = Main.rand.Next(-128, 129);
																			if (Main.netMode != 1)
																			{
																				for (int n = -5; n <= 5; n++)
																				{
																					for (int num6 = 0; num6 < 3200; num6++)
																					{
																						if (Collision.SolidCollision(((Entity)npc).Center + new Vector2((float)(n * 256 + xOffset), (float)num6), 0, 0) || Collision.WetCollision(((Entity)npc).Center + new Vector2((float)(n * 256 + xOffset), (float)num6), 0, 0))
																						{
																							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + new Vector2((float)(n * 256 + xOffset), (float)num6), Vector2.Zero, ModContent.ProjectileType<BubbleColumn>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																							break;
																						}
																					}
																				}
																			}
																			if (Main.netMode != 1 && masterMode && npc.life < npc.lifeMax / 3)
																			{
																				for (int num7 = 0; num7 < 3200; num7++)
																				{
																					if (Collision.SolidCollision(new Vector2(targetPos4.X - (float)(qj.spawnType * 800), ((Entity)npc).Center.Y + (float)num7 + 35f), 0, 0) || Collision.WetCollision(new Vector2(targetPos4.X - (float)(qj.spawnType * 800), ((Entity)npc).Center.Y + (float)num7 + 35f), 0, 0))
																					{
																						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), new Vector2(targetPos4.X - (float)(qj.spawnType * 800), ((Entity)npc).Center.Y + (float)num7), Vector2.UnitX * (float)qj.spawnType, ModContent.ProjectileType<HighTide>(), WaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																						break;
																					}
																				}
																			}
																			SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
																		}
																		qj.counter = 0;
																		npc.localAI[0] = (float)Math.PI * 3f / 4f;
																	}
																	else if (npc.ai[1] > 140f && npc.ai[1] % 70f > 0f && npc.ai[1] < 350f)
																	{
																		float atkAdj = npc.ai[1] % 70f;
																		npc.localAI[0] = (float)Math.PI / 4f * (3f - (float)Math.Abs(Math.Sin(atkAdj / 70f * (float)Math.PI)) * 2f);
																		qj.counter = ((atkAdj > 35f && atkAdj < 49f) ? 3 : ((atkAdj > 28f && atkAdj < 56f) ? 2 : ((atkAdj > 14f && atkAdj < 63f) ? 1 : 0)));
																	}
																	if (npc.ai[1] > 140f && npc.ai[1] < 340f)
																	{
																		if (Main.netMode != 2)
																		{
																			for (int num8 = 0; num8 < 3; num8++)
																			{
																				Vector2 randomSpot = Main.screenPosition;
																				randomSpot.X += Main.rand.Next(Main.screenWidth);
																				randomSpot.Y += Main.rand.Next(Main.screenHeight);
																				if (Collision.DrownCollision(randomSpot, 1, 1, 1f, true))
																				{
																					Main.dust[Dust.NewDust(randomSpot - new Vector2(3f), 1, 1, 226, 0f, 0f, 0, default(Color), 0.4f)].noGravity = true;
																				}
																			}
																		}
																		if (Collision.DrownCollision(((Entity)Main.LocalPlayer).position, ((Entity)Main.LocalPlayer).width, ((Entity)Main.LocalPlayer).height, Main.LocalPlayer.gravDir, true))
																		{
																			Main.LocalPlayer.AddBuff(144, 2, true, false);
																		}
																	}
																	((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
																	rotation4 = ((Entity)npc).velocity.X / 45f;
																	float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
																	npc.localAI[2] = tentacle * -0.12f;
																	npc.localAI[3] = tentacle * 0.12f;
																}
															}
														}
														else
														{
															float atkAdj = (legendaryMode ? 15f : 30f);
															if ((npc.ai[1] += 1f) > atkAdj * 2f)
															{
																npc.alpha = 0;
																((Entity)npc).velocity.Y = 0f;
																List<int> attacks = new List<int> { 8, 9 };
																bool shouldDoMoreAttacks = true;
																Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
																while (enumerator.MoveNext())
																{
																	if (enumerator.Current.ModProjectile is JammingJellyfish)
																	{
																		shouldDoMoreAttacks = false;
																		break;
																	}
																}
																if (shouldDoMoreAttacks)
																{
																	attacks.Add(10);
																	if (npc.life < npc.lifeMax / 3 && Main.expertMode)
																	{
																		attacks.Add(11);
																	}
																}
																attacks.Remove((int)npc.ai[3]);
																npc.ai[0] = attacks[Main.rand.Next(attacks.Count)];
																npc.ai[1] = 0f;
																npc.netUpdate = true;
															}
															else
															{
																targetPos4.Y -= 240f;
																((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.002f;
																((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
																rotation4 = ((Entity)npc).velocity.X / 45f;
																float tentacle = (float)Math.Sin(npc.ai[1] / atkAdj * (float)Math.PI);
																qj.speed = (-(float)Math.PI / 4f + tentacle * 0.01f) * (float)qj.spawnType;
																npc.localAI[0] = (float)Math.PI / 8f + tentacle * 0.18f;
																npc.localAI[1] = -(float)Math.PI / 16f + tentacle * -0.03f;
																npc.localAI[2] = tentacle * -0.18f;
																npc.localAI[3] = tentacle * 0.15f;
																if (Math.Abs(tentacle) > 0.5f)
																{
																	qj.counter = 1;
																}
															}
														}
													}
													else
													{
														bool shouldProgress = !NPC.AnyNPCs(ModContent.NPCType<DistractingJellyfish>()) && !NPC.AnyNPCs(ModContent.NPCType<SpittingJellyfish>()) && !NPC.AnyNPCs(ModContent.NPCType<ZealousJellyfish>());
														if ((npc.ai[1] += 1f) > 180f)
														{
															JellyfishTrioTotalHealth = 0;
															npc.alpha = 0;
															npc.ai[0] += 1f;
															npc.ai[1] = 0f;
															npc.netUpdate = true;
														}
														else if (npc.ai[1] < 20f)
														{
															npc.dontTakeDamage = true;
															qj.counter = (int)MathHelper.Lerp(0f, 4f, npc.ai[1] / 20f);
															if (((Entity)npc).velocity != Vector2.Zero)
															{
																if (((Vector2)(ref ((Entity)npc).velocity)).Length() < 1f)
																{
																	((Entity)npc).velocity = Vector2.Zero;
																}
																else
																{
																	((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
																}
															}
															rotation4 = ((Entity)npc).velocity.X / 45f;
															npc.localAI[0] = (float)Math.PI / 4f * npc.ai[1] / 20f;
															npc.localAI[1] = -(float)Math.PI / 20f * npc.ai[1] / 20f;
															npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * npc.ai[1] / 20f;
															npc.localAI[3] = 0f - MathHelper.ToRadians(npc.ai[1] * 2f);
														}
														else if (npc.ai[1] == 20f)
														{
															qj.counter = 3;
															((Entity)npc).velocity = -new Vector2((float)Math.Sign(shootDir4.X), 4f) * 3f;
														}
														else if (npc.ai[1] > 20f && npc.ai[1] < 60f)
														{
															float atkAdj = MathHelper.Min(20f, npc.ai[1] - 20f);
															qj.counter = (int)MathHelper.Lerp(3f, 0f, atkAdj / 20f);
															rotation4 = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
															((Entity)npc).velocity.Y += 0.6f;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.99f;
															npc.localAI[0] = (float)Math.PI / 4f * (1f - atkAdj / 20f);
															npc.localAI[1] = -(float)Math.PI / 20f * (1f - atkAdj / 20f);
															npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * (1f - atkAdj / 20f);
															npc.localAI[3] = 0f - MathHelper.ToRadians(40f * (1f - atkAdj / 20f));
															if (!bossRush && (int)npc.ai[1] == 59 && !Collision.WetCollision(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height) && !Collision.SolidCollision(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height))
															{
																npc.ai[1] -= 0.95f;
															}
														}
														else if (npc.ai[1] < 120f)
														{
															npc.ai[1] = (int)npc.ai[1];
															targetPos4.Y += 320f;
															((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.003f;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
															float tentacle = (float)Math.Sin(npc.ai[1] / 30f * (float)Math.PI);
															npc.localAI[0] = tentacle * 0.18f;
															npc.localAI[1] = tentacle * -0.03f;
															npc.localAI[2] = tentacle * -0.09f;
															npc.localAI[3] = tentacle * 0.045f;
															if (Math.Abs(tentacle) > 0.5f)
															{
																qj.counter = 1;
															}
															rotation4 = ((!(((Entity)npc).Distance(targetPos4) > 160f)) ? (((Entity)npc).velocity.X / 30f) : (Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f));
															if (!(npc.ai[1] > 60f))
															{
																JellyfishTrioTotalHealth = 0;
																if (Main.netMode != 1)
																{
																	int s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X + Main.rand.Next(-420, 421), (int)((Entity)npc).Center.Y + Main.rand.Next(-60, 61), ModContent.NPCType<ZealousJellyfish>(), 0, 0f, 0f, 0f, 0f, 0);
																	Main.npc[s].target = npc.target;
																	if (s < Main.maxNPCs && Main.netMode == 2)
																	{
																		NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
																	}
																	s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X + Main.rand.Next(-420, 421), (int)((Entity)npc).Center.Y + Main.rand.Next(-60, 61), ModContent.NPCType<DistractingJellyfish>(), 0, 0f, 0f, 0f, 0f, 0);
																	Main.npc[s].target = npc.target;
																	if (s < Main.maxNPCs && Main.netMode == 2)
																	{
																		NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
																	}
																	s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X + Main.rand.Next(-420, 421), (int)((Entity)npc).Center.Y + Main.rand.Next(-60, 61), ModContent.NPCType<SpittingJellyfish>(), 0, 0f, 0f, 0f, 0f, 0);
																	Main.npc[s].target = npc.target;
																	if (s < Main.maxNPCs && Main.netMode == 2)
																	{
																		NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
																	}
																}
															}
														}
														else if (shouldProgress)
														{
															npc.dontTakeDamage = false;
															((Entity)npc).velocity.Y = 0f - MathHelper.Lerp(16f, 0f, (npc.ai[1] - 120f) / 60f);
															float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
															npc.localAI[0] = MathHelper.Lerp(0f, (float)Math.PI / 8f, (npc.ai[1] - 120f) / 60f);
															npc.localAI[1] = MathHelper.Lerp(0f, -(float)Math.PI / 16f, (npc.ai[1] - 120f) / 60f);
															npc.localAI[2] = tentacle * -0.18f;
															npc.localAI[3] = tentacle * 0.015f;
															rotation4 = ((!(((Entity)npc).Top.Y > targetPos4.Y)) ? (((Entity)npc).velocity.X / 30f) : (Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f));
															if (qj.spawnType == 0)
															{
																qj.spawnType = Math.Sign(shootDir4.X);
															}
															if (qj.spawnType == 0)
															{
																qj.spawnType = Math.Sign(((Entity)npc).velocity.X);
															}
															qj.spawnFrequency++;
															qj.speed = MathHelper.SmoothStep((float)Math.PI * 2f, -(float)Math.PI / 4f, (npc.ai[1] - 120f) / 60f) * (float)qj.spawnType;
															if (Math.Abs(tentacle) > 0.5f)
															{
																qj.counter = 1;
															}
														}
														else
														{
															npc.ai[1] = 60f;
														}
													}
												}
												else if (npc.ai[1] == 0f && !Collision.WetCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height * 8) && !Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height * 8))
												{
													npc.ai[0] = 5.5f;
													npc.netUpdate = true;
												}
												else if ((npc.ai[1] += 1f) > 360f)
												{
													npc.alpha = 0;
													npc.ai[3] = npc.ai[0];
													npc.ai[0] = 1f;
													npc.ai[1] = 0f;
													npc.ai[2] = 0f;
													npc.netUpdate = true;
												}
												else
												{
													if (npc.ai[1] < 20f)
													{
														qj.counter = (int)MathHelper.Lerp(0f, 4f, npc.ai[1] / 20f);
														if (((Entity)npc).velocity != Vector2.Zero)
														{
															if (((Vector2)(ref ((Entity)npc).velocity)).Length() < 1f)
															{
																((Entity)npc).velocity = Vector2.Zero;
															}
															else
															{
																((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
															}
														}
														rotation4 = ((Entity)npc).velocity.X / 45f;
														npc.localAI[0] = (float)Math.PI / 4f * npc.ai[1] / 20f;
														npc.localAI[1] = -(float)Math.PI / 20f * npc.ai[1] / 20f;
														npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * npc.ai[1] / 20f;
														npc.localAI[3] = 0f - MathHelper.ToRadians(npc.ai[1] * 2f);
													}
													else if (npc.ai[1] == 20f)
													{
														qj.counter = 3;
														((Entity)npc).velocity = -new Vector2((float)Math.Sign(shootDir4.X), 4f) * 3f;
													}
													else if (npc.ai[1] > 20f && npc.ai[1] < 80f)
													{
														float atkAdj = MathHelper.Min(20f, npc.ai[1] - 20f);
														qj.counter = (int)MathHelper.Lerp(3f, 0f, atkAdj / 20f);
														rotation4 = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
														((Entity)npc).velocity.Y += 0.6f;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.99f;
														npc.localAI[0] = (float)Math.PI / 4f * (1f - atkAdj / 20f);
														npc.localAI[1] = -(float)Math.PI / 20f * (1f - atkAdj / 20f);
														npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * (1f - atkAdj / 20f);
														npc.localAI[3] = 0f - MathHelper.ToRadians(40f * (1f - atkAdj / 20f));
														if (!bossRush && (int)npc.ai[1] == 79 && !Collision.WetCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height) && !Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
														{
															npc.ai[1] -= 0.95f;
														}
													}
													else if (npc.ai[1] < 300f)
													{
														npc.ai[1] = (int)npc.ai[1];
														if (npc.ai[1] == 270f)
														{
															if (Main.netMode != 2)
															{
																int p = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 5f, Main.rgbToHsl(Colors._liquidColors[0]).X, 0f);
																Main.projectile[p].localAI[0] = 1f;
																Main.projectile[p].localAI[1] = 0.7f;
															}
															SoundEngine.PlaySound(ref SoundID.Splash, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														}
														if (npc.ai[1] > 160f && Main.netMode != 1 && npc.ai[1] <= (legendaryMode ? 260f : 280f) && npc.ai[1] % (legendaryMode ? 20f : 40f) == 0f)
														{
															for (int num9 = -1; num9 <= 1; num9++)
															{
																if (num9 != 0)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * (float)((Entity)npc).height * 0.5f + ((Entity)npc).velocity, new Vector2((float)(Main.rand.Next(25) * num9) + ((Math.Sign(targetPos4.X - ((Entity)npc).Center.X) == num9) ? (Math.Abs(((Entity)Main.player[npc.target]).velocity.X) * (float)num9) : 0f), (float)(-Main.rand.Next(12) + 6)), ModContent.ProjectileType<DancingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, 0f, (float)Main.rand.Next(3), 0f);
																}
															}
														}
														targetPos4.Y += 320f;
														for (int num10 = 0; num10 < 1000; num10++)
														{
															if (Collision.WetCollision(targetPos4 - Vector2.One, 2, 2))
															{
																break;
															}
															if (Collision.SolidCollision(targetPos4 - Vector2.One, 2, 2))
															{
																break;
															}
															targetPos4.Y += 1f;
														}
														((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.003f;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
														if (npc.ai[1] > 120f)
														{
															float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
															npc.localAI[0] = tentacle * 0.18f;
															npc.localAI[1] = tentacle * -0.03f;
															npc.localAI[2] = tentacle * -0.09f;
															npc.localAI[3] = tentacle * 0.045f;
															if (Math.Abs(tentacle) > 0.5f)
															{
																qj.counter = 1;
															}
														}
														rotation4 = ((!(((Entity)npc).Distance(targetPos4) > 160f)) ? (((Entity)npc).velocity.X / 30f) : (Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f));
													}
													else
													{
														((Entity)npc).velocity.Y = 0f - MathHelper.Lerp(16f, 0f, (npc.ai[1] - 300f) / 60f);
														float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
														npc.localAI[0] = tentacle * 0.18f;
														npc.localAI[1] = tentacle * -0.03f;
														npc.localAI[2] = tentacle * -0.09f;
														npc.localAI[3] = tentacle * 0.045f;
														if (Math.Abs(tentacle) > 0.5f)
														{
															qj.counter = 1;
														}
														rotation4 = ((!(((Entity)npc).Top.Y > targetPos4.Y)) ? (((Entity)npc).velocity.X / 30f) : (Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f));
													}
													if (npc.ai[2] == 0f && ((Entity)npc).velocity.Y > 0f && Collision.WetCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
													{
														npc.ai[2] += 1f;
														SoundEngine.PlaySound(ref SoundID.Splash, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														if (Main.netMode != 1)
														{
															for (int num11 = -1; num11 <= 1; num11 += 2)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Top + Vector2.UnitX * (float)num11 * 32f, Vector2.UnitX * (float)num11 * 4f, ModContent.ProjectileType<HighTide>(), WaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
														}
													}
												}
											}
											else if ((npc.ai[1] += 1f) > 180f)
											{
												npc.alpha = 0;
												npc.ai[3] = (int)npc.ai[0];
												npc.ai[0] = 1f;
												npc.ai[1] = 0f;
												npc.ai[2] = 0f;
												npc.netUpdate = true;
											}
											else if (npc.ai[1] < 20f)
											{
												qj.counter = (int)MathHelper.Lerp(0f, 4f, npc.ai[1] / 20f);
												if (((Entity)npc).velocity != Vector2.Zero)
												{
													if (((Vector2)(ref ((Entity)npc).velocity)).Length() < 1f)
													{
														((Entity)npc).velocity = Vector2.Zero;
													}
													else
													{
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
													}
												}
												rotation4 = ((Entity)npc).velocity.X / 45f;
												npc.localAI[0] = (float)Math.PI / 4f * npc.ai[1] / 20f;
												npc.localAI[1] = -(float)Math.PI / 20f * npc.ai[1] / 20f;
												npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * npc.ai[1] / 20f;
												npc.localAI[3] = 0f - MathHelper.ToRadians(npc.ai[1] * 2f);
											}
											else if (npc.ai[1] == 20f)
											{
												qj.counter = 3;
												((Entity)npc).velocity = -new Vector2((float)Math.Sign(shootDir4.X), 4f) * 3f;
											}
											else if (npc.ai[1] > 20f && npc.ai[1] < 80f)
											{
												float atkAdj = MathHelper.Min(20f, npc.ai[1] - 20f);
												qj.counter = (int)MathHelper.Lerp(3f, 0f, atkAdj / 20f);
												rotation4 = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
												((Entity)npc).velocity.Y += 0.6f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.99f;
												npc.localAI[0] = (float)Math.PI / 4f * (1f - atkAdj / 20f);
												npc.localAI[1] = -(float)Math.PI / 20f * (1f - atkAdj / 20f);
												npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * (1f - atkAdj / 20f);
												npc.localAI[3] = 0f - MathHelper.ToRadians(40f * (1f - atkAdj / 20f));
											}
											else if (npc.ai[1] < 100f)
											{
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.003f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												if (npc.ai[1] > 120f)
												{
													float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
													npc.localAI[0] = tentacle * 0.18f;
													npc.localAI[1] = tentacle * -0.03f;
													npc.localAI[2] = tentacle * -0.09f;
													npc.localAI[3] = tentacle * 0.045f;
													if (Math.Abs(tentacle) > 0.5f)
													{
														qj.counter = 1;
													}
												}
												rotation4 = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
											}
											else
											{
												if (npc.ai[1] == 100f)
												{
													((Entity)npc).velocity = Vector2.Normalize(((Entity)npc).velocity) * 48f;
												}
												float tentacle = (float)Math.Sin((npc.ai[1] - 100f) / 20f * (float)Math.PI);
												npc.localAI[0] = tentacle * 0.18f;
												npc.localAI[1] = tentacle * -0.03f;
												npc.localAI[2] = tentacle * -0.09f;
												npc.localAI[3] = tentacle * 0.045f;
												if (Math.Abs(tentacle) > 0.5f)
												{
													qj.counter = 1;
												}
												rotation4 = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
												if (((Vector2)(ref ((Entity)npc).velocity)).Length() < 8f)
												{
													((Entity)npc).velocity.Y -= 0.24f;
												}
												else if (Main.netMode != 1 && Math.Abs(((Entity)npc).velocity.Y) < Math.Abs(((Entity)npc).velocity.X) && npc.ai[1] % 4f == 0f)
												{
													shootDir4 = Utils.NextVector2CircularEdge(Main.rand, 25f, 5f);
													if (Math.Sign(shootDir4.X) == Math.Sign(((Entity)npc).velocity.X))
													{
														shootDir4.X *= -1f;
													}
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * (float)((Entity)npc).height * 0.5f + ((Entity)npc).velocity, shootDir4, ModContent.ProjectileType<DancingJellyfish>(), JellyfishDamage, 0f, Main.myPlayer, 0f, (float)Main.rand.Next(3), 0f);
												}
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.96f;
											}
										}
										else if ((npc.ai[1] += 1f) > 360f)
										{
											npc.alpha = 0;
											npc.ai[3] = npc.ai[0];
											npc.ai[0] = 1f;
											npc.ai[1] = 0f;
											npc.netUpdate = true;
										}
										else
										{
											float atkAdj = npc.ai[1] % 120f;
											if (atkAdj < 20f)
											{
												targetPos4.Y -= 240f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.005f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												rotation4 = ((Entity)npc).velocity.X / 45f;
												npc.localAI[0] = -(float)Math.PI / 2f * atkAdj / 20f;
												npc.localAI[1] = 0f - MathHelper.ToRadians(atkAdj * 3f);
												npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj / 20f;
												npc.localAI[3] = 0f - MathHelper.ToRadians(atkAdj * 2f);
												qj.counter = (int)(atkAdj / 20f * 4f);
											}
											else if (atkAdj == 20f)
											{
												targetPos4.Y -= 240f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.005f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												rotation4 = ((Entity)npc).velocity.X / 45f;
												qj.counter = 3;
												npc.netUpdate = true;
											}
											else if (atkAdj < 40f)
											{
												targetPos4.Y -= 240f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.004f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												rotationSpeed4 /= 3f;
												qj.counter = 3;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
												rotation4 = Utils.ToRotation(shootDir4) - (float)Math.PI / 2f;
											}
											else if (atkAdj == 40f)
											{
												targetPos4.Y -= 240f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.003f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												rotationSpeed4 /= 5f;
												rotation4 = Utils.ToRotation(shootDir4) - (float)Math.PI / 2f;
												qj.counter = 3;
												((Entity)npc).velocity = Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * -8f;
												npc.netUpdate = true;
											}
											else if (atkAdj > 40f && atkAdj < 60f)
											{
												rotation4 = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
												qj.counter = (int)(4f - 4f * (atkAdj - 40f) / 20f);
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												npc.localAI[0] = MathHelper.Lerp(-(float)Math.PI / 2f, 0f, (atkAdj - 40f) / 20f);
												npc.localAI[1] = MathHelper.ToRadians(MathHelper.Lerp(-60f, -20f, (atkAdj - 40f) / 20f));
												npc.localAI[2] = MathHelper.ToRadians(MathHelper.Lerp(-110f, 0f, (atkAdj - 40f) / 20f));
												npc.localAI[3] = MathHelper.ToRadians(MathHelper.Lerp(-40f, -10f, (atkAdj - 40f) / 20f));
												if (atkAdj % 2f == 0f)
												{
													if (Main.netMode != 1)
													{
														Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)Main.rand.Next(-16, 17), (float)(((Entity)npc).height / 2)), (double)npc.rotation, default(Vector2)) * npc.scale, Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians((float)Main.rand.Next(-100, 101) * 0.1f) + npc.rotation), default(Vector2)) * 6f, ModContent.ProjectileType<BubbleBomb>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
													}
													SoundStyle val = ((atkAdj % 6f == 0f) ? SoundID.Item85 : ((atkAdj % 4f == 0f) ? SoundID.Item112 : SoundID.Item111));
													SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
												}
											}
											else if (atkAdj > 60f)
											{
												targetPos4.Y -= 240f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * new Vector2(0.0003f, 0.001f);
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
												rotationSpeed4 /= 4f;
												if (atkAdj > 90f)
												{
													qj.counter = 1;
												}
												else
												{
													rotation4 = ((Entity)npc).velocity.X / 45f;
												}
												npc.localAI[1] = MathHelper.ToRadians(MathHelper.Lerp(-20f, 0f, (atkAdj - 60f) / 60f));
												npc.localAI[3] = MathHelper.ToRadians(MathHelper.Lerp(-10f, 0f, (atkAdj - 60f) / 60f));
											}
										}
									}
									else if ((npc.ai[1] += 1f) > 240f)
									{
										npc.alpha = 0;
										npc.ai[3] = npc.ai[0];
										npc.ai[0] = 1f;
										npc.ai[1] = 0f;
										npc.netUpdate = true;
									}
									else
									{
										if (npc.ai[1] < 20f)
										{
											npc.localAI[0] = (float)Math.PI / 4f * npc.ai[1] / 20f * 3f;
											npc.localAI[1] = -(float)Math.PI / 4f * npc.ai[1] / 20f;
										}
										else if (npc.ai[1] > 220f)
										{
											npc.localAI[0] = (float)Math.PI / 4f * (1f - (npc.ai[1] - 220f) / 20f) * 3f;
											npc.localAI[1] = -(float)Math.PI / 4f * (1f - (npc.ai[1] - 220f) / 20f);
										}
										else if (npc.ai[1] % 12f == 0f)
										{
											int dir = ((npc.ai[1] % 24f == 0f) ? 1 : (-1));
											Vector2 tentaclePos2 = ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(30 * dir), 40f), (double)npc.rotation, default(Vector2)) * npc.scale;
											tentaclePos2 = DrawTentacles(npc, null, tentaclePos2, Color.Transparent, null, (0f - npc.localAI[0]) * (float)dir, 1f, npc.localAI[1] * (float)dir);
											if (Main.netMode != 1)
											{
												if (npc.ai[1] % 24f == 0f)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), tentaclePos2, -Vector2.UnitY * 6f, ModContent.ProjectileType<BubblePulse>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, (float)(npc.target + 1));
												}
												else
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), tentaclePos2, -Vector2.UnitY * 6f, ModContent.ProjectileType<BubblePulse>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, (float)(npc.target + 1));
												}
											}
											SoundEngine.PlaySound(ref SoundID.Item112, (Vector2?)tentaclePos2, (SoundUpdateCallback)null);
										}
										targetPos4.Y -= 240f;
										((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.002f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
										rotation4 = ((Entity)npc).velocity.X / 45f;
										float tentacle = (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI);
										npc.localAI[2] = tentacle * -0.06f;
										npc.localAI[3] = tentacle * 0.03f;
									}
								}
								else if ((npc.ai[1] += 1f) > 360f)
								{
									npc.alpha = 0;
									npc.ai[3] = npc.ai[0];
									npc.ai[0] = 1f;
									npc.ai[1] = 0f;
									npc.netUpdate = true;
								}
								else
								{
									float atkAdj = npc.ai[1] % 120f;
									if (atkAdj < 20f)
									{
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
										rotation4 = ((Entity)npc).velocity.X / 45f;
										npc.localAI[0] = -(float)Math.PI / 2f * atkAdj / 20f;
										npc.localAI[1] = 0f;
										npc.localAI[2] = (0f - MathHelper.ToRadians(110f)) * atkAdj / 20f;
										npc.localAI[3] = 0f - MathHelper.ToRadians(atkAdj);
										qj.counter = (int)(atkAdj / 20f * 4f);
									}
									else if (atkAdj == 20f)
									{
										qj.counter = 3;
										SoundEngine.PlaySound(ref SoundID.Item111, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										if (Main.netMode != 1)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), DrawTentacles(npc, null, ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 20f, Color.Transparent, null, 0f, (float)Math.Cos((0f - (npc.localAI[2] + npc.localAI[3])) / 3f), 0f), Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 16f, ModContent.ProjectileType<BubbleBomb>(), BubbleDamage, 0f, Main.myPlayer, (float)(((Entity)npc).whoAmI + 1), 1f, npc.ai[1] + 20f);
										}
										npc.netUpdate = true;
									}
									else if (atkAdj < 40f)
									{
										rotationSpeed4 /= 2f;
										qj.counter = 3;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
										rotation4 = Utils.ToRotation(shootDir4) - (float)Math.PI / 2f;
									}
									else if (atkAdj == 40f)
									{
										qj.counter = 3;
										SoundEngine.PlaySound(ref SoundID.Item85, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										((Entity)npc).velocity = Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * -8f;
										npc.netUpdate = true;
									}
									else if (atkAdj > 40f && atkAdj < 60f)
									{
										qj.counter = (int)(4f - 4f * (atkAdj - 40f) / 20f);
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
										npc.localAI[0] = MathHelper.Lerp(-(float)Math.PI / 2f, (float)Math.PI / 2f, (atkAdj - 40f) / 20f);
										npc.localAI[1] = 0f;
										npc.localAI[2] = MathHelper.ToRadians(MathHelper.Lerp(-110f, 110f, (atkAdj - 40f) / 20f));
										npc.localAI[3] = MathHelper.ToRadians(MathHelper.Lerp(-20f, 20f, (atkAdj - 40f) / 20f));
									}
									else if (atkAdj > 60f)
									{
										if (atkAdj > 90f)
										{
											qj.counter = 1;
										}
										rotationSpeed4 /= 4f;
										targetPos4.Y -= 240f;
										((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * new Vector2(0.0003f, 0.001f);
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
										rotation4 = ((Entity)npc).velocity.X / 45f;
										npc.localAI[0] = MathHelper.Lerp((float)Math.PI / 2f, 0f, (atkAdj - 60f) / 60f);
										npc.localAI[1] = 0f;
										npc.localAI[2] = MathHelper.ToRadians(MathHelper.Lerp(110f, 0f, (atkAdj - 60f) / 60f));
										npc.localAI[3] = MathHelper.ToRadians(MathHelper.Lerp(20f, 0f, (atkAdj - 60f) / 60f));
									}
								}
							}
							else
							{
								float atkAdj = (legendaryMode ? 30f : 60f);
								if ((npc.ai[1] += 1f) > atkAdj * 2f)
								{
									npc.alpha = 0;
									((Entity)npc).velocity.Y = 0f;
									List<int> attacks2 = new List<int> { 2, 3, 4, 5 };
									attacks2.Remove((int)npc.ai[3]);
									npc.ai[0] = attacks2[Main.rand.Next(attacks2.Count)];
									npc.ai[1] = 0f;
									npc.netUpdate = true;
								}
								else
								{
									targetPos4.Y -= 240f;
									((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos4 - ((Entity)npc).Center) * 0.002f;
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
									rotation4 = ((Entity)npc).velocity.X / 45f;
									float tentacle = (float)Math.Sin(npc.ai[1] / atkAdj * (float)Math.PI);
									npc.localAI[0] = tentacle * 0.18f;
									npc.localAI[1] = tentacle * -0.03f;
									npc.localAI[2] = tentacle * -0.09f;
									npc.localAI[3] = tentacle * 0.045f;
									if (Math.Abs(tentacle) > 0.5f)
									{
										qj.counter = 1;
									}
								}
							}
						}
						else
						{
							if (npc.ai[1] == 0f)
							{
								qj.diverOffset = ((!ThoriumWorld.downedQueenJellyfish) ? 1 : 0);
								if (Main.netMode != 1)
								{
									((Entity)npc).Center = targetPos4 + new Vector2(Utils.NextBool(Main.rand, 2) ? (-240f) : 240f, 640f);
									npc.netUpdate = true;
								}
								npc.alpha = 255;
							}
							else
							{
								if (npc.alpha > 0)
								{
									npc.alpha -= 15;
								}
								((Entity)npc).velocity.Y = 0f - MathHelper.Lerp(32f, 0f, npc.ai[1] / 60f);
							}
							if ((npc.ai[1] += 1f) > 60f)
							{
								npc.alpha = 0;
								((Entity)npc).velocity.Y = 0f;
								npc.ai[0] += 1f;
								npc.ai[1] = 0f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
							qj.spawnType = 0;
							qj.speed = 0f;
						}
					}
					if (rotation4 < 0f)
					{
						rotation4 += (float)Math.PI * 2f;
					}
					else if (rotation4 > (float)Math.PI * 2f)
					{
						rotation4 -= (float)Math.PI * 2f;
					}
					if (npc.rotation < rotation4)
					{
						if (rotation4 - npc.rotation > (float)Math.PI)
						{
							npc.rotation -= rotationSpeed4;
						}
						else
						{
							npc.rotation += rotationSpeed4;
						}
					}
					else if (npc.rotation > rotation4)
					{
						if (npc.rotation - rotation4 > (float)Math.PI)
						{
							npc.rotation += rotationSpeed4;
						}
						else
						{
							npc.rotation -= rotationSpeed4;
						}
					}
					if (npc.rotation > rotation4 - rotationSpeed4 && npc.rotation < rotation4 + rotationSpeed4 && npc.rotation != rotation4)
					{
						npc.rotation = rotation4;
					}
					if (npc.rotation < 0f)
					{
						npc.rotation += (float)Math.PI * 2f;
					}
					else if (npc.rotation > (float)Math.PI * 2f)
					{
						npc.rotation -= (float)Math.PI * 2f;
					}
					if (npc.rotation > rotation4 - rotationSpeed4 && npc.rotation < rotation4 + rotationSpeed4 && npc.rotation != rotation4)
					{
						npc.rotation = rotation4;
					}
				}
				catch
				{
				}
			}
		}
		return false;
	}

	public override void PostAI(NPC npc)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		bool sync = false;
		if (Utils.HasNaNs(((Entity)npc).position))
		{
			((Entity)npc).position = ((Entity)npc).oldPosition;
			sync = true;
		}
		if (Utils.HasNaNs(((Entity)npc).velocity))
		{
			((Entity)npc).velocity = ((Entity)npc).oldVelocity;
			if (Utils.HasNaNs(((Entity)npc).velocity))
			{
				((Entity)npc).velocity = Vector2.Zero;
			}
			sync = true;
		}
		if (sync && Main.netMode != 1)
		{
			NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	internal static Vector2 DrawTentacles(NPC npc, SpriteBatch sprite, Vector2 tentaclePos, Color lightColor, Texture2D texture, float curl, float stretch, float spin)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		Vector2 side = Utils.RotatedBy(Vector2.UnitX, (double)npc.rotation, default(Vector2)) * npc.scale;
		int halfHeight = ((texture != null) ? texture.Height : 40) / 2;
		spin += npc.rotation;
		if (curl > 0f)
		{
			for (int i = 0; i < halfHeight; i++)
			{
				float rotation = curl / (float)halfHeight * (float)i;
				if (sprite != null)
				{
					sprite.Draw(texture, tentaclePos + side * (float)texture.Width * 0.5f, (Rectangle?)new Rectangle(0, i * 2, texture.Width, 2), lightColor, spin + rotation, new Vector2((float)texture.Width, 0f), new Vector2(1f, stretch) * npc.scale, (SpriteEffects)0, 0f);
				}
				tentaclePos += Utils.RotatedBy(Vector2.UnitY, (double)(spin + rotation), default(Vector2)) * npc.scale * 2f * stretch;
			}
		}
		else if (curl < 0f)
		{
			for (int j = 0; j < halfHeight; j++)
			{
				float rotation2 = curl / (float)halfHeight * (float)j;
				if (sprite != null)
				{
					sprite.Draw(texture, tentaclePos - side * (float)texture.Width * 0.5f, (Rectangle?)new Rectangle(0, j * 2, texture.Width, 2), lightColor, spin + rotation2, new Vector2(0f, 0f), new Vector2(1f, stretch) * npc.scale, (SpriteEffects)0, 0f);
				}
				tentaclePos += Utils.RotatedBy(Vector2.UnitY, (double)(spin + rotation2), default(Vector2)) * npc.scale * 2f * stretch;
			}
		}
		else
		{
			Vector2 down = Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 2f;
			if (sprite != null)
			{
				sprite.Draw(texture, tentaclePos + down, (Rectangle?)null, lightColor, spin, new Vector2((float)(texture.Width / 2), 2f), new Vector2(1f, stretch) * npc.scale, (SpriteEffects)0, 0f);
			}
			tentaclePos += down * (float)halfHeight * ((texture != null) ? 1f : 2f) * stretch;
		}
		if (curl != 0f)
		{
			tentaclePos += side * curl * (float)((texture != null) ? texture.Width : 8) * 0.5f;
		}
		return tentaclePos;
	}

	public override bool PreDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).PreDraw(npc, sprite, screenPosition, lightColor);
		}
		lightColor = npc.GetNPCColorTintedByBuffs(lightColor);
		Vector2 center = ((Entity)npc).Center - screenPosition;
		ModNPC modNPC = npc.ModNPC;
		QueenJellyfish qj = (QueenJellyfish)(object)((modNPC is QueenJellyfish) ? modNPC : null);
		if (qj != null)
		{
			Vector2 side = Utils.RotatedBy(Vector2.UnitX, (double)npc.rotation, default(Vector2)) * npc.scale;
			Vector2 down = Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale;
			Texture2D texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/QueenJellyfish", (AssetRequestMode)2).Value;
			Texture2D tentacle = ModContent.Request<Texture2D>("ThoriumRework/NPCs/QueenJellyfish_Tentacle", (AssetRequestMode)2).Value;
			Vector2 tentaclePos = center + down * (float)(texture.Height / 8 - (npc.IsABestiaryIconDummy ? 10 : 2));
			Vector2[] tentacleTips = (Vector2[])(object)new Vector2[5]
			{
				DrawTentacles(npc, sprite, tentaclePos + side * 30f, lightColor, tentacle, 0f - npc.localAI[0], 1f, npc.localAI[1]),
				DrawTentacles(npc, sprite, tentaclePos - side * 30f, lightColor, tentacle, npc.localAI[0], 1f, 0f - npc.localAI[1]),
				DrawTentacles(npc, sprite, tentaclePos + side * 16f, lightColor, tentacle, 0f - npc.localAI[2], 1f, npc.localAI[3]),
				DrawTentacles(npc, sprite, tentaclePos - side * 16f, lightColor, tentacle, npc.localAI[2], 1f, 0f - npc.localAI[3]),
				DrawTentacles(npc, sprite, tentaclePos, lightColor, tentacle, 0f, (float)Math.Cos((0f - (npc.localAI[2] + npc.localAI[3])) / 3f), 0f)
			};
			if (!Main.gamePaused && !npc.IsABestiaryIconDummy)
			{
				for (int i = 0; i < tentacleTips.Length; i++)
				{
					int num234 = Dust.NewDust(tentacleTips[i] + screenPosition - new Vector2(3f), 1, 1, 33, 0f, 0f, 100, default(Color), 0.4f);
					Dust obj = Main.dust[num234];
					obj.scale *= 1.4f + (float)Main.rand.Next(10) * 0.1f;
					Dust obj2 = Main.dust[num234];
					obj2.velocity *= 0.2f;
					Dust obj3 = Main.dust[num234];
					obj3.velocity += ((Entity)npc).velocity;
					Main.dust[num234].noGravity = true;
				}
			}
			int frame = (npc.IsABestiaryIconDummy ? 1 : (qj.counter % 4));
			if (qj.diverOffset == 1)
			{
				texture = ModContent.Request<Texture2D>("ThoriumMod/NPCs/BossQueenJellyfish/QueenJellyfish_Diver", (AssetRequestMode)2).Value;
				sprite.Draw(texture, center + down * (float)(qj.counter + 2) * 4f * npc.scale, (Rectangle?)null, lightColor, npc.rotation, Utils.Size(texture) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
			}
			texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/QueenJellyfish", (AssetRequestMode)2).Value;
			sprite.Draw(texture, center + down * (float)(texture.Height / 8) * npc.scale, (Rectangle?)new Rectangle(0, texture.Height / 4 * frame, texture.Width, texture.Height / 4), lightColor, npc.rotation, new Vector2((float)(texture.Width / 2), (float)(texture.Height / 4)), npc.scale, (SpriteEffects)0, 0f);
			texture = ModContent.Request<Texture2D>("ThoriumMod/NPCs/BossQueenJellyfish/QueenJellyfish_Effect", (AssetRequestMode)2).Value;
			sprite.Draw(texture, center - down * (float)(texture.Height / 8 - (npc.IsABestiaryIconDummy ? (-14) : 2) - frame switch
			{
				3 => 32, 
				2 => 26, 
				1 => 8, 
				_ => 0, 
			}) * npc.scale, (Rectangle?)null, lightColor, npc.rotation, new Vector2((float)(texture.Width / 2), (float)texture.Height), npc.scale, (SpriteEffects)0, 0f);
			if (qj.spawnFrequency > 0)
			{
				texture = ModContent.Request<Texture2D>("Terraria/Images/Projectile_47", (AssetRequestMode)2).Value;
				sprite.Draw(texture, tentacleTips[(qj.spawnType == 0) ? 4 : ((qj.spawnType <= 0) ? 1 : 0)], (Rectangle?)null, lightColor * ((float)qj.spawnFrequency / 60f), npc.rotation + qj.speed + (float)Math.PI / 4f, Utils.Size(texture) * 0.66f, npc.scale, (SpriteEffects)0, 0f);
			}
			npc.scale = 0f;
			return false;
		}
		return true;
	}

	public override void PostDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		if (!ThoriumRework.Disabled && npc.ModNPC is QueenJellyfish)
		{
			npc.scale = 1.2f;
		}
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		if (Main.netMode != 0)
		{
			for (int i = 0; i < npc.localAI.Length; i++)
			{
				binaryWriter.Write(npc.localAI[i]);
			}
			if (npc.ModNPC is QueenJellyfish)
			{
				binaryWriter.Write(npc.rotation);
			}
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
	{
		if (Main.netMode != 0)
		{
			for (int i = 0; i < npc.localAI.Length; i++)
			{
				npc.localAI[i] = binaryReader.ReadSingle();
			}
			if (npc.ModNPC is QueenJellyfish)
			{
				npc.rotation = binaryReader.ReadSingle();
			}
		}
	}
}
