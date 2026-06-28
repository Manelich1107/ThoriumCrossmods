using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class BoreanStriderRework : GlobalNPC
{
	public static int SpitDamage = 20;

	public static int ShardDamage = 21;

	public static int ShockwaveDamage = 22;

	private Vector2? originalPos;

	private static readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

	private Vector2[] limbPos;

	public override bool IsCloneable => true;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().strider;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (npc.type != thorium.Find<ModNPC>("BoreanStrider").Type && npc.type != thorium.Find<ModNPC>("BoreanStriderPopped").Type && npc.type != thorium.Find<ModNPC>("BoreanHopper").Type)
		{
			return npc.type == thorium.Find<ModNPC>("BoreanMyte").Type;
		}
		return true;
	}

	public override void SetDefaults(NPC npc)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3] { "SetDefenseDamageNPC", npc, true });
		}
		ModNPC modNPC = npc.ModNPC;
		if (modNPC != null && ((ModType)modNPC).Name.Contains("BoreanStrider"))
		{
			limbPos = (Vector2[])(object)new Vector2[6];
			npc.lifeMax *= 2;
			npc.defense += 4;
		}
		else
		{
			limbPos = (Vector2[])(object)new Vector2[2];
			npc.takenDamageMultiplier = 2f / 3f;
			npc.defense += 8;
		}
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (ThoriumRework.Disabled)
		{
			return;
		}
		SpitDamage = 20;
		ShardDamage = 21;
		ShockwaveDamage = 22;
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
				SpitDamage *= 2;
				ShardDamage *= 2;
				ShockwaveDamage *= 2;
			}
		}
	}

	public override GlobalNPC Clone(NPC npc, NPC npcClone)
	{
		BoreanStriderRework bs = ((GlobalType<NPC, GlobalNPC>)this).Clone(npc, npcClone) as BoreanStriderRework;
		if (limbPos != null)
		{
			bs.limbPos = limbPos;
		}
		return (GlobalNPC)(object)bs;
	}

	public override void Unload()
	{
		limbPos = null;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_20df: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_2118: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e60: Unknown result type (might be due to invalid IL or missing references)
		//IL_23dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_352e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2861: Unknown result type (might be due to invalid IL or missing references)
		//IL_3557: Unknown result type (might be due to invalid IL or missing references)
		//IL_29fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2250: Unknown result type (might be due to invalid IL or missing references)
		//IL_225b: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3583: Unknown result type (might be due to invalid IL or missing references)
		//IL_358e: Unknown result type (might be due to invalid IL or missing references)
		//IL_171a: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2502: Unknown result type (might be due to invalid IL or missing references)
		//IL_250c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c88: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_3248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_30dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3083: Unknown result type (might be due to invalid IL or missing references)
		//IL_3088: Unknown result type (might be due to invalid IL or missing references)
		//IL_173f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1744: Unknown result type (might be due to invalid IL or missing references)
		//IL_1754: Unknown result type (might be due to invalid IL or missing references)
		//IL_1764: Unknown result type (might be due to invalid IL or missing references)
		//IL_1769: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_35f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2323: Unknown result type (might be due to invalid IL or missing references)
		//IL_232b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1807: Unknown result type (might be due to invalid IL or missing references)
		//IL_158a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1594: Unknown result type (might be due to invalid IL or missing references)
		//IL_1599: Unknown result type (might be due to invalid IL or missing references)
		//IL_151c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f31: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_338f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3394: Unknown result type (might be due to invalid IL or missing references)
		//IL_3397: Unknown result type (might be due to invalid IL or missing references)
		//IL_339c: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_154a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1555: Unknown result type (might be due to invalid IL or missing references)
		//IL_1858: Unknown result type (might be due to invalid IL or missing references)
		//IL_1659: Unknown result type (might be due to invalid IL or missing references)
		//IL_1663: Unknown result type (might be due to invalid IL or missing references)
		//IL_1668: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1870: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3331: Unknown result type (might be due to invalid IL or missing references)
		//IL_3336: Unknown result type (might be due to invalid IL or missing references)
		//IL_3340: Unknown result type (might be due to invalid IL or missing references)
		//IL_1892: Unknown result type (might be due to invalid IL or missing references)
		//IL_1897: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3013: Unknown result type (might be due to invalid IL or missing references)
		//IL_3018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1920: Unknown result type (might be due to invalid IL or missing references)
		//IL_1930: Unknown result type (might be due to invalid IL or missing references)
		//IL_1935: Unknown result type (might be due to invalid IL or missing references)
		//IL_193a: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_109d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1107: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Unknown result type (might be due to invalid IL or missing references)
		//IL_120a: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd7: Expected O, but got Unknown
		//IL_1295: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1970: Unknown result type (might be due to invalid IL or missing references)
		//IL_197f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1984: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		//IL_13df: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_131c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1336: Unknown result type (might be due to invalid IL or missing references)
		//IL_135c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_1366: Unknown result type (might be due to invalid IL or missing references)
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1162: Unknown result type (might be due to invalid IL or missing references)
		//IL_1159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f53: Expected O, but got Unknown
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_141a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_143a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1431: Unknown result type (might be due to invalid IL or missing references)
		//IL_1182: Unknown result type (might be due to invalid IL or missing references)
		//IL_1179: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_145a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1451: Unknown result type (might be due to invalid IL or missing references)
		//IL_147a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1480: Unknown result type (might be due to invalid IL or missing references)
		//IL_1485: Unknown result type (might be due to invalid IL or missing references)
		//IL_148a: Unknown result type (might be due to invalid IL or missing references)
		//IL_148f: Unknown result type (might be due to invalid IL or missing references)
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
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "BoreanMyte")
		{
			if (npc.ai[3] < float.PositiveInfinity)
			{
				return true;
			}
			if (((Entity)npc).width != ((Entity)npc).height)
			{
				((Entity)npc).height = ((Entity)npc).width;
			}
			npc.rotation = Utils.ToRotation(((Entity)npc).velocity) + (float)Math.PI / 2f;
			npc.target = Main.npc[(int)npc.ai[0] - 1].target;
			((Entity)npc).velocity = ((Entity)npc).velocity + Vector2.Normalize(((Entity)Main.player[npc.target]).Center - ((Entity)npc).Center) * 0.23f;
			((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC same = enumerator.Current;
				if (same.type == npc.type && ((Entity)same).whoAmI != ((Entity)npc).whoAmI && ((Entity)same).Distance(((Entity)npc).Center) < (float)((((Entity)npc).width + ((Entity)npc).height) / 2))
				{
					((Entity)npc).velocity = ((Entity)npc).velocity - Vector2.Normalize(((Entity)same).Center - ((Entity)npc).Center);
					break;
				}
			}
			return false;
		}
		try
		{
			ModNPC modNPC2 = npc.ModNPC;
			NPC strider;
			float num6;
			int num7;
			bool num8;
			float num5;
			float offsetX;
			if (((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "BoreanHopper")
			{
				if (npc.ai[3] < float.PositiveInfinity)
				{
					return true;
				}
				npc.aiStyle = -1;
				if (((Entity)npc).width != 8)
				{
					((Entity)npc).position.X += ((Entity)npc).width / 2 - 4;
				}
				((Entity)npc).width = 8;
				npc.damage = 0;
				npc.knockBackResist = 0f;
				strider = Main.npc[(int)npc.ai[0] - 1];
				bool collidingWithGround = false;
				if (strider.ai[2] == 0f && !strider.noTileCollide && ((Entity)strider).Bottom.Y < ((Entity)npc).Bottom.Y)
				{
					while (Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, strider.localAI[0] != 0f || ((Entity)Main.player[strider.target]).Bottom.Y <= ((Entity)npc).Bottom.Y))
					{
						((Entity)npc).position.Y -= 1f;
						collidingWithGround = true;
					}
				}
				ModNPC modNPC3 = strider.ModNPC;
				if (modNPC3 != null && ((ModType)modNPC3).Name.Contains("BoreanStrider"))
				{
					BoreanStriderRework bs = strider.GetGlobalNPC<BoreanStriderRework>();
					if (bs != null && npc.ai[1] < (float)bs.limbPos.Length)
					{
						bs.limbPos[(int)npc.ai[1]] = ((Entity)npc).Bottom;
					}
				}
				if (!((Entity)strider).active)
				{
					ModNPC modNPC4 = strider.ModNPC;
					if (((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "BoreanStriderPopped" || Main.netMode < 2)
					{
						IEntitySource source_Death = ((Entity)npc).GetSource_Death((string)null);
						Vector2 center = ((Entity)npc).Center;
						Vector2 zero = Vector2.Zero;
						ModNPC modNPC5 = npc.ModNPC;
						Gore.NewGoreDirect(source_Death, center, zero, (modNPC5 != null) ? ((ModType)modNPC5).Mod.Find<ModGore>("BoreanStriderGore3").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
					}
					((Entity)npc).active = false;
					return false;
				}
				npc.realLife = ((Entity)strider).whoAmI;
				if (npc.justHit && npc.life < strider.life)
				{
					strider.life = npc.life;
				}
				else
				{
					npc.life = strider.life;
				}
				npc.lifeMax = strider.lifeMax;
				npc.noGravity = false;
				if (npc.ai[2] > 0f)
				{
					npc.ai[2] -= 1f;
					((Entity)npc).Bottom = Vector2.Lerp(limbPos[1], limbPos[0], npc.ai[2] / 5f) - new Vector2(0f, (float)Math.Sin((float)Math.PI * npc.ai[2] / 5f) * 6f);
					if (npc.ai[2] == 0f)
					{
						limbPos[0] = limbPos[1];
					}
					return false;
				}
				if (strider.ai[2] == 0f)
				{
					Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
					while (enumerator.MoveNext())
					{
						NPC same2 = enumerator.Current;
						if (same2.type == npc.type && ((Entity)same2).whoAmI != ((Entity)npc).whoAmI && ((npc.ai[1] % 2f == 0f) ? (same2.ai[1] % 2f == 0f) : (same2.ai[1] % 2f != 0f)) && npc.ai[1] != same2.ai[1] && same2.ai[2] > 0f)
						{
							return false;
						}
					}
				}
				offsetX = ((Entity)strider).Center.X;
				if (((Entity)npc).velocity.X == 0f)
				{
					num5 = npc.ai[1];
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
										if (num5 == 5f)
										{
											offsetX += 108f;
										}
									}
									else
									{
										offsetX -= 108f;
									}
								}
								else
								{
									offsetX += 162f;
								}
							}
							else
							{
								offsetX -= 162f;
							}
						}
						else
						{
							offsetX += 216f;
						}
					}
					else
					{
						offsetX -= 216f;
					}
				}
				if (strider.ai[2] > 0f)
				{
					bool doNotSnapHandsToGround = ((Entity)strider).velocity.Y < 0f || npc.ai[2] == 2f;
					if (npc.localAI[3] < 1f)
					{
						npc.localAI[3] += 0.1f;
					}
					else
					{
						npc.localAI[3] = 1f;
					}
					((Entity)npc).Bottom = new Vector2(offsetX, ((Entity)strider).Bottom.Y + 44f) - ((Entity)strider).velocity * npc.localAI[3] * 0.1f;
					if (strider.ai[1] > 30f)
					{
						if (strider.ai[0] == 4f && npc.ai[1] > 3f)
						{
							if (strider.ai[1] - 30f < 30f)
							{
								((Entity)npc).position.Y -= (strider.ai[1] - 30f) * 2f;
							}
							else if (strider.ai[1] - 30f > 55f)
							{
								((Entity)npc).position.Y -= (1f - (strider.ai[1] - 30f - 55f) / 5f) * 60f;
								ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
								{
									PositionInWorld = ((Entity)npc).Top,
									MovementVector = Vector2.UnitY,
									UniqueInfoPiece = (byte)(Main.rgbToHsl(Colors._liquidColors[3]).X * 255f)
								}, (int?)null);
							}
							else
							{
								((Entity)npc).position.Y -= 60f;
							}
							if (strider.ai[1] - 30f == 60f)
							{
								for (int i = 0; i < 16; i++)
								{
									Vector2 spawnPos = Utils.NextVector2Circular(Main.rand, 1f, 1f) - Vector2.UnitY;
									ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
									{
										PositionInWorld = ((Entity)npc).Bottom + spawnPos * 8f,
										MovementVector = spawnPos * 16f,
										UniqueInfoPiece = (byte)(Main.rgbToHsl(Colors._liquidColors[3]).X * 255f)
									}, (int?)null);
								}
								if (Main.netMode != 1)
								{
									if (Main.expertMode)
									{
										for (int j = 0; j < 6; j++)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom - Vector2.UnitY * 20f, -Vector2.UnitY * 10f + Utils.NextVector2Circular(Main.rand, 8f, 6f), ModContent.ProjectileType<IceShard>(), ShardDamage, 0f, Main.myPlayer, (float)(j % 3), 0f, 0f);
										}
									}
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom - Vector2.UnitY * 20f, Vector2.UnitY * 16f, thorium.Find<ModProjectile>("BlizzardStart").Type, ShockwaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
								}
								SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)npc).Bottom, (SoundUpdateCallback)null);
								Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Bottom, Vector2.UnitY, 4f, 8f, 60, 1600f, "Borean Stomp"));
							}
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							doNotSnapHandsToGround = true;
						}
						else if (strider.ai[0] == 5f && ((strider.ai[3] > 0f) ? (npc.ai[1] == 5f) : (npc.ai[1] == 4f)))
						{
							if (strider.ai[1] - 30f < 30f)
							{
								((Entity)npc).position.Y -= (strider.ai[1] - 30f) * 3f;
							}
							else if (strider.ai[1] - 30f > 55f)
							{
								((Entity)npc).position.Y -= (1f - (strider.ai[1] - 30f - 55f) / 5f) * 90f;
								ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
								{
									PositionInWorld = ((Entity)npc).Top,
									MovementVector = Vector2.UnitY,
									UniqueInfoPiece = (byte)(Main.rgbToHsl(Colors._liquidColors[3]).X * 255f)
								}, (int?)null);
							}
							else
							{
								((Entity)npc).position.Y -= 90f;
							}
							if (strider.ai[1] - 30f == 60f)
							{
								for (int k = 0; k < 16; k++)
								{
									Vector2 spawnPos2 = Utils.NextVector2Circular(Main.rand, 1f, 1f) - Vector2.UnitY;
									ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
									{
										PositionInWorld = ((Entity)npc).Bottom + spawnPos2 * 8f,
										MovementVector = spawnPos2 * 16f,
										UniqueInfoPiece = (byte)(Main.rgbToHsl(Colors._liquidColors[3]).X * 255f)
									}, (int?)null);
								}
								if (Main.netMode != 1)
								{
									if (Main.expertMode)
									{
										for (int l = 0; l < 6; l++)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom - Vector2.UnitY * 20f, new Vector2(strider.ai[3] * 8f, -8f) + Utils.NextVector2Circular(Main.rand, 5f, 7f), ModContent.ProjectileType<IceShard>(), ShardDamage, 0f, Main.myPlayer, (float)(l % 3), 0f, 0f);
										}
									}
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom - Vector2.UnitY * 20f, Vector2.UnitX * strider.ai[3] * 6f, ModContent.ProjectileType<Glacier>(), ShockwaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
								}
								SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)npc).Bottom, (SoundUpdateCallback)null);
								Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Bottom, Vector2.UnitY, 4f, 8f, 60, 1600f, "Borean Stomp"));
							}
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							doNotSnapHandsToGround = true;
						}
						else if (strider.ai[0] == 6f && ((strider.ai[3] > 0f) ? (npc.ai[1] == 5f) : (npc.ai[1] == 4f)))
						{
							if (strider.ai[1] - 30f < 30f)
							{
								((Entity)npc).position = ((Entity)npc).position + new Vector2(strider.ai[3] * 90f * (strider.ai[1] - 30f) / 30f, (strider.ai[1] - 30f) / 30f * (strider.ai[1] - 30f) / 30f * -160f);
							}
							else if (strider.ai[1] - 30f > 55f)
							{
								((Entity)npc).position.X += (1f - (strider.ai[1] - 30f - 55f) / 5f) * 90f * strider.ai[3];
							}
							else
							{
								((Entity)npc).position = ((Entity)npc).position + new Vector2(strider.ai[3] * ((float)Math.Sin((float)Math.PI * (strider.ai[1] - 30f - 30f) / 25f) * 30f + 90f), -160f * (1f - (strider.ai[1] - 30f - 30f) / 25f));
								if (strider.ai[1] % 3f == 0f && Main.netMode != 1)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, -Vector2.Normalize(Vector2.Lerp((strider.ai[3] > 0f) ? ((Entity)strider).BottomRight : ((Entity)strider).BottomLeft, (strider.ai[3] < 0f) ? ((Entity)strider).TopLeft : ((Entity)strider).TopRight, (strider.ai[1] - 30f - 30f) / 25f) - ((Entity)npc).Bottom), thorium.Find<ModProjectile>("BlizzardFang").Type, ShardDamage, 0f, Main.myPlayer, 0f, 0f, legendaryMode ? 16f : 8f);
								}
							}
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							doNotSnapHandsToGround = true;
						}
						else if (strider.ai[0] == 10f && ((strider.ai[3] > 0f) ? (npc.ai[1] == 5f) : (npc.ai[1] == 4f)))
						{
							if (strider.ai[1] - 30f <= 60f)
							{
								if (strider.ai[1] - 30f < 30f)
								{
									((Entity)npc).position = ((Entity)npc).position + new Vector2(strider.ai[3] * 90f * (strider.ai[1] - 30f) / 30f, (strider.ai[1] - 30f) / 30f * (strider.ai[1] - 30f) / 30f * 32f);
								}
								else if (strider.ai[1] - 30f > 55f)
								{
									((Entity)npc).position = ((Entity)npc).position + new Vector2(90f * (0f - strider.ai[3]), 32f) * (1f - (strider.ai[1] - 30f - 55f) / 5f);
								}
								else
								{
									((Entity)npc).position = ((Entity)npc).position + new Vector2(strider.ai[3] * MathHelper.Lerp(90f, -90f, (strider.ai[1] - 30f - 30f) / 25f), (float)Math.Sin((float)Math.PI * (strider.ai[1] - 30f - 30f) / 25f) * 30f + 32f);
									if (strider.ai[1] % 3f == 0f && Main.netMode != 1)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, -Vector2.Normalize(Vector2.Lerp((strider.ai[3] < 0f) ? ((Entity)strider).BottomRight : ((Entity)strider).BottomLeft, (strider.ai[3] > 0f) ? ((Entity)strider).TopLeft : ((Entity)strider).TopRight, (strider.ai[1] - 30f - 30f) / 25f) - ((Entity)npc).Bottom), thorium.Find<ModProjectile>("BlizzardFang").Type, ShardDamage, 0f, Main.myPlayer, 0f, 0f, legendaryMode ? 16f : 8f);
									}
								}
							}
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							doNotSnapHandsToGround = true;
						}
					}
					if (((Entity)strider).velocity.Y >= 0f)
					{
						while (Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, strider.localAI[0] != 0f || ((Entity)Main.player[strider.target]).Bottom.Y <= ((Entity)npc).Bottom.Y))
						{
							((Entity)npc).position.Y -= 1f;
							collidingWithGround = true;
						}
					}
					if (collidingWithGround)
					{
						strider.localAI[3] += 1f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
					}
					else
					{
						if (!doNotSnapHandsToGround)
						{
							for (int m = 0; m < 32; m++)
							{
								if (Collision.SolidCollision(((Entity)npc).position + Vector2.UnitY * (float)m, ((Entity)npc).width, ((Entity)npc).height, strider.localAI[0] != 0f || ((Entity)Main.player[strider.target]).Bottom.Y <= ((Entity)npc).Bottom.Y))
								{
									((Entity)npc).position.Y += m;
									collidingWithGround = true;
									break;
								}
							}
						}
						if (collidingWithGround)
						{
							strider.localAI[3] += 1f;
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
						}
						else if (((Entity)npc).velocity.Y > 1f)
						{
							strider.localAI[2] += 1f;
						}
					}
					return false;
				}
				npc.localAI[3] = 0f;
				if (collidingWithGround)
				{
					strider.localAI[3] += 1f;
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
				}
				else if (((Entity)npc).velocity.Y > 1f)
				{
					strider.localAI[2] += 1f;
				}
				if (((Entity)strider).velocity.X == 0f && ((Entity)npc).Center.X != offsetX && npc.ai[2] == 0f)
				{
					limbPos[0] = ((Entity)npc).Bottom;
					limbPos[1] = new Vector2(offsetX, ((Entity)strider).Bottom.Y + 44f);
					npc.ai[2] = 5f;
					npc.netUpdate = true;
					return false;
				}
				num6 = offsetX;
				num7 = Math.Sign(((Entity)strider).velocity.X);
				if (!(((Entity)strider).velocity.X > 0f))
				{
					if (npc.ai[1] != 4f)
					{
						num8 = npc.ai[1] == 1f;
						goto IL_17f4;
					}
				}
				else if (npc.ai[1] != 5f)
				{
					num8 = npc.ai[1] == 0f;
					goto IL_17f4;
				}
				goto IL_17fa;
			}
			npc.aiStyle = -1;
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f)
				{
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					npc.alpha = (int)MathHelper.Lerp(255f, 0f, (float)npc.timeLeft * 0.05f);
					return false;
				}
			}
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = Vector2.Normalize(targetPos - ((Entity)npc).Center);
			bool hover = true;
			num5 = npc.ai[0];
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
													if (num5 == 10f)
													{
														if (npc.ai[3] == 0f)
														{
															npc.ai[3] = Math.Sign(shootDir.X);
														}
														if (npc.ai[1] < 30f)
														{
															((Entity)npc).velocity.X = 0f;
														}
														else if (npc.ai[1] == 30f)
														{
															if (npc.ai[2] == 0f)
															{
																((Entity)npc).velocity = new Vector2(0f, -32f);
															}
															npc.ai[2] = 2f;
														}
														else if (npc.ai[1] < 180f)
														{
															if (Main.netMode != 1 && ((Entity)Main.player[npc.target]).Bottom.Y > ((Entity)npc).Top.Y + 80f && npc.ai[1] > 60f && npc.ai[1] % 15f == 0f)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, Vector2.UnitY * 7f, thorium.Find<ModProjectile>("FrostMytePro").Type, SpitDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
															targetPos.Y -= 360f;
															((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.004f;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
														}
														else
														{
															npc.ai[2] = ((npc.localAI[3] > 0f) ? 0f : 1f);
															((Entity)npc).velocity.X *= 0.9f;
														}
														hover = npc.ai[2] == 2f;
														npc.rotation = ((Entity)npc).velocity.X / 75f * (1f - Math.Clamp(((Entity)npc).velocity.Y, 0f, 10f) / 10f);
														npc.localAI[0] = 0f;
														if ((npc.ai[1] += 1f) > 180f && ((Entity)npc).velocity.Y == 0f)
														{
															npc.localAI[1] = npc.ai[0];
															npc.ai[0] = 6f;
															npc.ai[1] = 0f;
															npc.ai[2] = 0f;
															((Entity)npc).velocity.X = 0f;
															npc.TargetClosest(true);
															npc.netUpdate = true;
														}
													}
												}
												else
												{
													if (npc.ai[1] < 30f)
													{
														((Entity)npc).velocity.X = 0f;
													}
													else if (npc.ai[1] == 30f)
													{
														if (npc.ai[2] == 0f)
														{
															((Entity)npc).velocity = new Vector2(0f, -32f);
														}
														npc.ai[2] = 2f;
													}
													else if (npc.ai[1] < 120f)
													{
														targetPos.Y -= 360f;
														((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.004f;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
													}
													else
													{
														npc.ai[2] = ((npc.localAI[3] > 0f) ? 0f : 1f);
														((Entity)npc).velocity.X *= 0.9f;
													}
													hover = npc.ai[2] == 2f;
													npc.rotation = ((Entity)npc).velocity.X / 75f * (1f - Math.Clamp(((Entity)npc).velocity.Y, 0f, 10f) / 10f);
													npc.localAI[0] = 0f;
													if ((npc.ai[1] += 1f) > 120f && ((Entity)npc).velocity.Y == 0f)
													{
														npc.localAI[1] = npc.ai[0];
														npc.ai[0] = 4f;
														npc.ai[1] = 0f;
														npc.ai[2] = 0f;
														npc.ai[3] = 0f;
														((Entity)npc).velocity.X = 0f;
														npc.TargetClosest(true);
														npc.netUpdate = true;
													}
												}
											}
											else
											{
												if (npc.ai[3] == 0f)
												{
													npc.ai[3] = Math.Sign(shootDir.X);
												}
												((Entity)npc).velocity.X = 0f;
												npc.rotation = (float)Math.Sin(npc.ai[1] / 15f * ((float)Math.PI * 2f)) * MathHelper.ToRadians(15f) * (0f - npc.ai[3]);
												if ((npc.ai[1] += 1f) > 120f)
												{
													npc.ai[1] = 0f;
													npc.ai[2] = 0f;
													npc.ai[3] = 0f;
													npc.TargetClosest(true);
													npc.Transform(thorium.Find<ModNPC>("BoreanStriderPopped").Type);
													if (Main.netMode < 2)
													{
														IEntitySource source_Death2 = ((Entity)npc).GetSource_Death((string)null);
														Vector2 topLeft = ((Entity)npc).TopLeft;
														Vector2 zero2 = Vector2.Zero;
														ModNPC modNPC6 = npc.ModNPC;
														Gore.NewGoreDirect(source_Death2, topLeft, zero2, (modNPC6 != null) ? ((ModType)modNPC6).Mod.Find<ModGore>("BoreanStriderEggGore1").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
														IEntitySource source_Death3 = ((Entity)npc).GetSource_Death((string)null);
														Vector2 topRight = ((Entity)npc).TopRight;
														Vector2 zero3 = Vector2.Zero;
														ModNPC modNPC7 = npc.ModNPC;
														Gore.NewGoreDirect(source_Death3, topRight, zero3, (modNPC7 != null) ? ((ModType)modNPC7).Mod.Find<ModGore>("BoreanStriderEggGore2").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
														IEntitySource source_Death4 = ((Entity)npc).GetSource_Death((string)null);
														Vector2 top = ((Entity)npc).Top;
														Vector2 zero4 = Vector2.Zero;
														ModNPC modNPC8 = npc.ModNPC;
														Gore.NewGoreDirect(source_Death4, top, zero4, (modNPC8 != null) ? ((ModType)modNPC8).Mod.Find<ModGore>("BoreanStriderEggGore3").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
														IEntitySource source_Death5 = ((Entity)npc).GetSource_Death((string)null);
														Vector2 center2 = ((Entity)npc).Center;
														Vector2 zero5 = Vector2.Zero;
														ModNPC modNPC9 = npc.ModNPC;
														Gore.NewGoreDirect(source_Death5, center2, zero5, (modNPC9 != null) ? ((ModType)modNPC9).Mod.Find<ModGore>("BoreanStriderEggGore4").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
													}
													npc.ai[0] = 1f;
													npc.netUpdate = true;
												}
											}
										}
										else
										{
											if (npc.ai[3] == 0f)
											{
												npc.ai[3] = Math.Sign(shootDir.X);
											}
											((Entity)npc).velocity.X = 0f;
											npc.rotation = (float)Math.Sin(npc.ai[1] / 15f * ((float)Math.PI * 2f)) * MathHelper.ToRadians(15f) * (0f - npc.ai[3]);
											if (Main.netMode != 1 && npc.ai[1] % 15f == 0f && npc.ai[1] > 0f)
											{
												int s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, thorium.Find<ModNPC>("BoreanMyte").Type, 0, (float)(((Entity)npc).whoAmI + 1), 0f, 0f, float.PositiveInfinity, 0);
												Main.npc[s].damage = npc.damage;
												((Entity)Main.npc[s]).velocity = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f) - Vector2.UnitY;
												((Entity)Main.npc[s]).velocity.Y /= 2f;
												NPC obj2 = Main.npc[s];
												((Entity)obj2).velocity = ((Entity)obj2).velocity * 15f;
												if (s < Main.maxNPCs && Main.netMode == 2)
												{
													NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
												}
											}
											if ((npc.ai[1] += 1f) > 60f)
											{
												npc.localAI[1] = 2f;
												npc.ai[0] = 1f;
												npc.ai[1] = 0f;
												npc.ai[2] = 0f;
												npc.ai[3] = 0f;
												npc.TargetClosest(true);
												npc.netUpdate = true;
											}
										}
									}
									else
									{
										if (npc.ai[1] == 0f && masterMode)
										{
											npc.ai[1] += 15f;
										}
										if (npc.ai[3] == 0f)
										{
											npc.ai[3] = Math.Sign(shootDir.X);
										}
										npc.rotation = (((Entity)npc).velocity.X = 0f);
										if (npc.ai[1] > 30f)
										{
											npc.rotation = MathHelper.Min((float)Math.Abs(3.1415927410125732 * Math.Sin((npc.ai[1] - 30f) / 60f) * 1.5), 1f) * MathHelper.ToRadians(15f) * (0f - npc.ai[3]);
											npc.ai[2] = 1f;
										}
										if ((npc.ai[1] += 1f) > 90f)
										{
											npc.localAI[1] = npc.ai[0];
											npc.ai[0] = 1f;
											npc.ai[1] = 0f;
											npc.ai[2] = 0f;
											npc.ai[3] = 0f;
											npc.TargetClosest(true);
											npc.netUpdate = true;
										}
										if (npc.ai[1] % 3f != 0f && npc.ai[1] > 60f && npc.ai[1] < 85f && masterMode)
										{
											npc.ai[1] += 1f;
										}
									}
								}
								else
								{
									if (npc.ai[1] == 0f && masterMode)
									{
										npc.ai[1] += 15f;
									}
									if (npc.ai[3] == 0f)
									{
										npc.ai[3] = Math.Sign(shootDir.X);
									}
									npc.rotation = (((Entity)npc).velocity.X = 0f);
									if (npc.ai[1] > 30f)
									{
										npc.rotation = MathHelper.Min((float)Math.Abs(3.1415927410125732 * Math.Sin((npc.ai[1] - 30f) / 60f) * 1.5), 1f) * MathHelper.ToRadians(15f) * (0f - npc.ai[3]);
										npc.ai[2] = 1f;
									}
									if ((npc.ai[1] += 1f) > 90f)
									{
										npc.localAI[1] = npc.ai[0] - 1f;
										npc.ai[0] = ((Utils.NextBool(Main.rand, 2) && masterMode) ? 4f : 1f);
										npc.ai[1] = 0f;
										npc.ai[2] = 0f;
										npc.ai[3] = 0f;
										npc.TargetClosest(true);
										npc.netUpdate = true;
									}
									if (npc.ai[1] == 60f && masterMode)
									{
										npc.ai[1] += 25f;
									}
								}
							}
							else
							{
								if (npc.ai[1] == 0f && masterMode)
								{
									npc.ai[1] += 15f;
								}
								npc.rotation = (((Entity)npc).velocity.X = 0f);
								if (npc.ai[1] > 30f)
								{
									npc.ai[2] = 1f;
								}
								if ((npc.ai[1] += 1f) > 90f)
								{
									npc.localAI[1] = npc.ai[0];
									npc.ai[0] = 1f;
									npc.ai[1] = 0f;
									npc.ai[2] = 0f;
									npc.TargetClosest(true);
									npc.netUpdate = true;
								}
								if (npc.ai[1] == 60f && masterMode)
								{
									npc.ai[1] += 25f;
								}
							}
						}
						else
						{
							npc.rotation = (((Entity)npc).velocity.X = 0f);
							if (npc.ai[1] > 30f)
							{
								npc.localAI[0] = 0f;
								npc.ai[2] = 1f;
								hover = false;
							}
							if ((npc.ai[1] += 1f) > 40f && ((Entity)npc).velocity.Y == 0f)
							{
								npc.localAI[1] = npc.ai[0];
								if (Utils.NextBool(Main.rand, 2))
								{
									npc.ai[0] += 1f;
								}
								else
								{
									npc.ai[0] = 1f;
								}
								npc.ai[1] = 0f;
								npc.ai[2] = 0f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
						}
					}
					else
					{
						if (npc.ai[1] < 30f)
						{
							((Entity)npc).velocity.X = 0f;
						}
						else if (npc.ai[1] == 30f)
						{
							if (npc.ai[2] == 0f)
							{
								((Entity)npc).velocity = new Vector2((float)Math.Sign(shootDir.X) * 8f, -16f);
							}
							npc.ai[2] = 1f;
						}
						hover = false;
						npc.rotation = ((Entity)npc).velocity.X / 75f * (1f - Math.Clamp(((Entity)npc).velocity.Y, 0f, 10f) / 10f);
						if (npc.ai[1] == 30f && ((Entity)npc).velocity.Y != 0f)
						{
							if (Main.expertMode)
							{
								if ((npc.ai[3] += 1f) > 16f)
								{
									npc.ai[3] = 0f;
								}
								if (Main.netMode != 1 && ((Entity)Main.player[npc.target]).Bottom.Y > ((Entity)npc).Top.Y + 80f && npc.ai[3] == 0f)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, Vector2.UnitY * 7f, thorium.Find<ModProjectile>("FrostMytePro").Type, SpitDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
								}
							}
						}
						else
						{
							npc.localAI[0] = 0f;
							if (npc.ai[1] > 30f)
							{
								npc.rotation = (((Entity)npc).velocity.X = 0f);
							}
							if ((npc.ai[1] += 1f) > 40f && ((Entity)npc).velocity.Y == 0f)
							{
								npc.localAI[1] = (int)npc.ai[0];
								npc.ai[0] = ((Utils.NextBool(Main.rand, 2) && masterMode) ? 4f : 1f);
								npc.ai[1] = 0f;
								npc.ai[2] = 0f;
								npc.ai[3] = 0f;
								((Entity)npc).velocity.X = 0f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
						}
					}
				}
				else
				{
					if (targetPos.X < ((Entity)npc).Left.X || targetPos.X > ((Entity)npc).Right.X)
					{
						((Entity)npc).velocity.X = Math.Clamp(((Entity)npc).velocity.X + (float)Math.Sign(shootDir.X) * 0.2f, -5f, 5f);
					}
					else
					{
						((Entity)npc).velocity.X = 0f;
					}
					npc.rotation = ((Entity)npc).velocity.X / 60f;
					npc.localAI[0] = -1f;
					ModNPC modNPC10 = npc.ModNPC;
					bool isPhase1 = ((modNPC10 != null) ? ((ModType)modNPC10).Name : null) == "BoreanStrider";
					if (npc.life < npc.lifeMax / 2 && isPhase1)
					{
						npc.ai[0] = 8f;
						npc.ai[1] = 0f;
						npc.ai[2] = 0f;
						npc.ai[3] = 0f;
						npc.localAI[1] = 0f;
						npc.netUpdate = true;
					}
					else if ((npc.ai[1] += 1f) > (legendaryMode ? 60f : (masterMode ? 90f : 120f)))
					{
						npc.ai[0] += 1f;
						if (((Entity)Main.player[npc.target]).Bottom.Y > ((Entity)npc).Bottom.Y + 48f)
						{
							npc.ai[0] += 1f;
						}
						else
						{
							List<int> attacks = new List<int> { 2, 4, 6, 7 };
							attacks.Remove((int)npc.localAI[1]);
							if (NPC.AnyNPCs(thorium.Find<ModNPC>("BoreanMyte").Type))
							{
								attacks.Remove(7);
							}
							if (!isPhase1)
							{
								attacks.Add(10);
							}
							npc.ai[0] = attacks[Main.rand.Next(attacks.Count)];
							if (npc.ai[0] == 4f)
							{
								npc.ai[0] = ((Math.Abs(targetPos.X - ((Entity)npc).Center.X) < 240f) ? 4f : 5f);
							}
							if (npc.ai[0] == 2f && !isPhase1)
							{
								npc.ai[0] = 9f;
							}
						}
						npc.ai[1] = 0f;
						npc.localAI[1] = 0f;
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
				}
			}
			else
			{
				bool stuck = !Collision.CanHitLine(((Entity)npc).Center, 0, 0, targetPos, 0, 0);
				if (Main.netMode != 1)
				{
					if (stuck)
					{
						((Entity)npc).Center = targetPos - Vector2.UnitY * 640f;
					}
					int s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)(((Entity)npc).Center.X - 216f), (int)((Entity)npc).Bottom.Y + 48, thorium.Find<ModNPC>("BoreanHopper").Type, ((Entity)npc).whoAmI, (float)(((Entity)npc).whoAmI + 1), 0f, 0f, float.PositiveInfinity, 0);
					Main.npc[s2].life = npc.life;
					Main.npc[s2].lifeMax = npc.lifeMax;
					Main.npc[s2].realLife = ((Entity)npc).whoAmI;
					if (s2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
					}
					s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)(((Entity)npc).Center.X + 216f), (int)((Entity)npc).Bottom.Y + 48, thorium.Find<ModNPC>("BoreanHopper").Type, ((Entity)npc).whoAmI, (float)(((Entity)npc).whoAmI + 1), 1f, 0f, float.PositiveInfinity, 0);
					Main.npc[s2].life = npc.life;
					Main.npc[s2].lifeMax = npc.lifeMax;
					Main.npc[s2].realLife = ((Entity)npc).whoAmI;
					if (s2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
					}
					s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)(((Entity)npc).Center.X - 162f), (int)((Entity)npc).Bottom.Y + 48, thorium.Find<ModNPC>("BoreanHopper").Type, ((Entity)npc).whoAmI, (float)(((Entity)npc).whoAmI + 1), 2f, 0f, float.PositiveInfinity, 0);
					Main.npc[s2].life = npc.life;
					Main.npc[s2].lifeMax = npc.lifeMax;
					Main.npc[s2].realLife = ((Entity)npc).whoAmI;
					if (s2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
					}
					s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)(((Entity)npc).Center.X + 162f), (int)((Entity)npc).Bottom.Y + 48, thorium.Find<ModNPC>("BoreanHopper").Type, ((Entity)npc).whoAmI, (float)(((Entity)npc).whoAmI + 1), 3f, 0f, float.PositiveInfinity, 0);
					Main.npc[s2].life = npc.life;
					Main.npc[s2].lifeMax = npc.lifeMax;
					Main.npc[s2].realLife = ((Entity)npc).whoAmI;
					if (s2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
					}
					s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)(((Entity)npc).Center.X - 108f), (int)((Entity)npc).Bottom.Y + 48, thorium.Find<ModNPC>("BoreanHopper").Type, ((Entity)npc).whoAmI, (float)(((Entity)npc).whoAmI + 1), 4f, 0f, float.PositiveInfinity, 0);
					Main.npc[s2].life = npc.life;
					Main.npc[s2].lifeMax = npc.lifeMax;
					Main.npc[s2].realLife = ((Entity)npc).whoAmI;
					if (s2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
					}
					s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)(((Entity)npc).Center.X + 108f), (int)((Entity)npc).Bottom.Y + 48, thorium.Find<ModNPC>("BoreanHopper").Type, ((Entity)npc).whoAmI, (float)(((Entity)npc).whoAmI + 1), 5f, 0f, float.PositiveInfinity, 0);
					Main.npc[s2].life = npc.life;
					Main.npc[s2].lifeMax = npc.lifeMax;
					Main.npc[s2].realLife = ((Entity)npc).whoAmI;
					if (s2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				if (stuck)
				{
					npc.ai[0] = 3f;
				}
				else
				{
					npc.ai[0] += 1f;
				}
				npc.TargetClosest(true);
				npc.netUpdate = true;
			}
			npc.noGravity = hover;
			npc.noTileCollide = (npc.localAI[2] > 0f && ((Entity)npc).velocity.Y == 0f) || (npc.ai[0] > 8f && hover);
			bool onSolidGround = Collision.SolidCollision(((Entity)npc).BottomLeft, ((Entity)npc).width, 64, false);
			if (!hover || npc.localAI[2] > 0f || !Collision.SolidCollision(((Entity)npc).BottomLeft, ((Entity)npc).width, 49, !onSolidGround && (npc.localAI[0] != 0f || ((Entity)Main.player[npc.target]).Bottom.Y < ((Entity)npc).Bottom.Y + 48f)))
			{
				npc.noGravity = false;
			}
			else if (Collision.SolidCollision(((Entity)npc).BottomLeft, ((Entity)npc).width, 47, !onSolidGround && (npc.localAI[0] != 0f || ((Entity)Main.player[npc.target]).Bottom.Y < ((Entity)npc).Bottom.Y + 48f)))
			{
				((Entity)npc).position.Y -= ((Entity)npc).velocity.Y + 1f;
			}
			else
			{
				((Entity)npc).velocity.Y = 0f;
			}
			npc.localAI[2] = (npc.localAI[3] = 0f);
			goto end_IL_0317;
			IL_17fa:
			int num9 = ((Math.Sign(((Entity)strider).Center.X - ((Entity)npc).Center.X) == Math.Sign(((Entity)strider).velocity.X)) ? 128 : 80);
			goto IL_1833;
			IL_1833:
			offsetX = num6 + (float)(num7 * num9);
			if (offsetX > 0f && Math.Sign(((Entity)strider).velocity.X) == Math.Sign(offsetX - ((Entity)npc).Center.X) && Math.Abs(offsetX - ((Entity)npc).Center.X) > 32f)
			{
				limbPos[0] = ((Entity)npc).Bottom;
				limbPos[1] = ((Entity)npc).Bottom + new Vector2(((Entity)strider).Center.X + ((Math.Sign(((Entity)strider).velocity.X) == Math.Sign(((Entity)strider).Center.X - ((Entity)npc).Center.X)) ? ((float)(-((Entity)strider).width)) : ((float)((Entity)strider).width * 1.5f)) * (float)Math.Sign(((Entity)strider).velocity.X) + ((Entity)strider).velocity.X - ((Entity)npc).Center.X, 0f);
				int tries = 16;
				while (--tries > 0 && Collision.SolidCollision(limbPos[1] + new Vector2(-4f, -1f), 8, 1, strider.localAI[0] != 0f || ((Entity)Main.player[strider.target]).Bottom.Y <= ((Entity)npc).Bottom.Y))
				{
					limbPos[1].Y -= 1f;
				}
				npc.ai[2] = 5f;
				npc.netUpdate = true;
			}
			return false;
			IL_17f4:
			if (num8)
			{
				goto IL_17fa;
			}
			num9 = 16;
			goto IL_1833;
			end_IL_0317:;
		}
		catch
		{
		}
		return false;
	}

	public override bool CheckActive(NPC npc)
	{
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "BoreanHopper" && npc.realLife > -1 && npc.ai[0] > 0f)
		{
			return !((Entity)Main.npc[(int)npc.ai[0] - 1]).active;
		}
		return true;
	}

	public override void OnKill(NPC npc)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		ModNPC modNPC = npc.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) != "BoreanStriderPopped") && Main.netMode != 2)
		{
			IEntitySource source_Death = ((Entity)npc).GetSource_Death((string)null);
			Vector2 bottom = ((Entity)npc).Bottom;
			Vector2 zero = Vector2.Zero;
			ModNPC modNPC2 = npc.ModNPC;
			Gore.NewGoreDirect(source_Death, bottom, zero, (modNPC2 != null) ? ((ModType)modNPC2).Mod.Find<ModGore>("BoreanStriderGore1").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
			IEntitySource source_Death2 = ((Entity)npc).GetSource_Death((string)null);
			Vector2 right = ((Entity)npc).Right;
			Vector2 zero2 = Vector2.Zero;
			ModNPC modNPC3 = npc.ModNPC;
			Gore.NewGoreDirect(source_Death2, right, zero2, (modNPC3 != null) ? ((ModType)modNPC3).Mod.Find<ModGore>("BoreanStriderGore2").Type : 11, npc.scale).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
		}
	}

	public override void OnHitPlayer(NPC npc, Player target, HurtInfo hurtInfo)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Mod FargoSouls = default(Mod);
		bool b = default(bool);
		int num;
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			object obj = FargoSouls.Call(new object[1] { "EternityMode" });
			if (obj is bool)
			{
				b = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		ModBuff debuff = default(ModBuff);
		if (((uint)num & (b ? 1u : 0u)) != 0 && FargoSouls.TryFind<ModBuff>("HypothermiaBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 120, true, false);
		}
		ModNPC modNPC = npc.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) != "BoreanMyte"))
		{
			target.AddBuff(44, 180, true, false);
			target.AddBuff(46, 300, false, false);
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, thorium.Find<ModProjectile>("IceAnomaly").Type, ShockwaveDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((Entity)npc).position = Vector2.Zero;
			npc.StrikeInstantKill();
		}
	}

	public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position)
	{
		ModNPC modNPC = npc.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) == "BoreanHopper") || npc.realLife <= -1)
		{
			return null;
		}
		return false;
	}

	private void DrawLimbs(NPC npc, SpriteBatch sprite, Vector2 startPos, Color lightColor, Texture2D texture1, Texture2D texture2, Texture2D glow, bool left, Vector2 endPos)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		float limbRot1 = (left ? (-(float)Math.PI) : 0f);
		int attempts = 1000;
		float lerpAmount = MathHelper.ToRadians(100f / (float)attempts);
		if (!npc.IsABestiaryIconDummy)
		{
			while (--attempts > 0 && Vector2.Distance(startPos + Utils.RotatedBy(Vector2.UnitX, (double)limbRot1, default(Vector2)) * 84f * npc.scale, endPos) < 116f * npc.scale)
			{
				limbRot1 = ((!left) ? (limbRot1 - lerpAmount) : (limbRot1 + lerpAmount));
			}
			if (Utils.ToRotationVector2(limbRot1).Y > 0f)
			{
				while (--attempts > 0 && Vector2.Distance(startPos + Utils.RotatedBy(Vector2.UnitX, (double)limbRot1, default(Vector2)) * 84f * npc.scale, endPos) > 118f * npc.scale)
				{
					limbRot1 = ((!left) ? (limbRot1 + lerpAmount) : (limbRot1 - lerpAmount));
				}
			}
		}
		float limbRot2 = Utils.ToRotation(endPos - (startPos + Utils.RotatedBy(Vector2.UnitX, (double)limbRot1, default(Vector2)) * 84f * npc.scale));
		if (npc.IsABestiaryIconDummy)
		{
			limbRot1 = MathHelper.ToRadians(left ? 40f : (-40f));
			limbRot2 = MathHelper.ToRadians(left ? (-60f) : 60f);
		}
		else
		{
			if (Utils.ToRotationVector2(limbRot2).Y < Utils.ToRotationVector2(limbRot1).Y)
			{
				limbRot1 = limbRot2;
			}
			if (left)
			{
				limbRot1 += (float)Math.PI;
				limbRot2 += (float)Math.PI;
			}
		}
		sprite.Draw(texture1, startPos, (Rectangle?)null, lightColor, limbRot1, new Vector2((float)(left ? 84 : 2), 6f), npc.scale, (SpriteEffects)(left ? 1 : 0), 0f);
		startPos += Utils.ToRotationVector2(limbRot1) * (left ? (-84f) : 84f) * npc.scale;
		sprite.Draw(texture2, startPos, (Rectangle?)null, lightColor, limbRot2, new Vector2((float)(left ? 116 : 2), 8f), npc.scale, (SpriteEffects)(left ? 1 : 0), 0f);
		if (glow != null)
		{
			sprite.Draw(glow, startPos, (Rectangle?)null, Color.White, limbRot2, new Vector2((float)(left ? 116 : 2), 8f), npc.scale, (SpriteEffects)(left ? 1 : 0), 0f);
		}
	}

	public override bool PreDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).PreDraw(npc, sprite, screenPosition, lightColor);
		}
		lightColor = npc.GetNPCColorTintedByBuffs(lightColor);
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "BoreanMyte")
		{
			if (npc.IsABestiaryIconDummy || npc.ai[3] < float.PositiveInfinity)
			{
				return true;
			}
			ModNPC modNPC2 = npc.ModNPC;
			Texture2D myte = ModContent.Request<Texture2D>((modNPC2 != null) ? modNPC2.Texture : null, (AssetRequestMode)2).Value;
			sprite.Draw(myte, ((Entity)npc).Center - screenPosition, (Rectangle?)npc.frame, lightColor, npc.rotation, new Vector2((float)myte.Width) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
			ModNPC modNPC3 = npc.ModNPC;
			myte = ModContent.Request<Texture2D>(((modNPC3 != null) ? modNPC3.Texture : null) + "_Glow", (AssetRequestMode)2).Value;
			sprite.Draw(myte, ((Entity)npc).Center - screenPosition, (Rectangle?)npc.frame, Color.White, npc.rotation, new Vector2((float)myte.Width) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
			originalPos = ((Entity)npc).position;
			((Entity)npc).position = Vector2.Zero;
			return false;
		}
		ModNPC modNPC4 = npc.ModNPC;
		if (((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "BoreanHopper")
		{
			if (npc.IsABestiaryIconDummy || npc.ai[3] < float.PositiveInfinity)
			{
				return true;
			}
			originalPos = ((Entity)npc).position;
			((Entity)npc).position = Vector2.Zero;
			return false;
		}
		Vector2 center = ((Entity)npc).Center - screenPosition;
		ModNPC modNPC5 = npc.ModNPC;
		Texture2D texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/" + ((modNPC5 != null) ? ((ModType)modNPC5).Name : null), (AssetRequestMode)2).Value;
		Texture2D limb1 = ModContent.Request<Texture2D>("ThoriumRework/NPCs/BoreanStrider_Limb1", (AssetRequestMode)2).Value;
		Texture2D limb2 = ModContent.Request<Texture2D>("ThoriumRework/NPCs/BoreanStrider_Limb2", (AssetRequestMode)2).Value;
		Texture2D glow = ModContent.Request<Texture2D>("ThoriumRework/NPCs/BoreanStrider_Limb2_Glow", (AssetRequestMode)2).Value;
		DrawLimbs(npc, sprite, center + Utils.RotatedBy(new Vector2(-25f, 11f), (double)npc.rotation, default(Vector2)) * npc.scale, lightColor, limb1, limb2, glow, left: true, limbPos[0] - screenPosition);
		DrawLimbs(npc, sprite, center + Utils.RotatedBy(new Vector2(25f, 11f), (double)npc.rotation, default(Vector2)) * npc.scale, lightColor, limb1, limb2, glow, left: false, limbPos[1] - screenPosition);
		DrawLimbs(npc, sprite, center + Utils.RotatedBy(new Vector2(-35f, 23f), (double)npc.rotation, default(Vector2)) * npc.scale, lightColor, limb1, limb2, glow, left: true, limbPos[2] - screenPosition);
		DrawLimbs(npc, sprite, center + Utils.RotatedBy(new Vector2(35f, 23f), (double)npc.rotation, default(Vector2)) * npc.scale, lightColor, limb1, limb2, glow, left: false, limbPos[3] - screenPosition);
		sprite.Draw(texture, center, (Rectangle?)null, lightColor, npc.rotation, Utils.Size(texture) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
		ModNPC modNPC6 = npc.ModNPC;
		if (((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "BoreanStriderPopped")
		{
			texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/BoreanStriderWings", (AssetRequestMode)2).Value;
			sprite.Draw(texture, center, (Rectangle?)new Rectangle(0, texture.Height / 4 * ((npc.ai[2] == 2f) ? (Main.LocalPlayer.miscCounter % 4) : 0), texture.Width, texture.Height / 4), lightColor, npc.rotation, new Vector2((float)texture.Width, (float)(texture.Height / 4)) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
			texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/BoreanStriderFace", (AssetRequestMode)2).Value;
			sprite.Draw(texture, center, (Rectangle?)null, lightColor, npc.rotation, Utils.Size(texture) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
		}
		ModNPC modNPC7 = npc.ModNPC;
		texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/" + ((modNPC7 != null) ? ((ModType)modNPC7).Name : null) + "_Glow", (AssetRequestMode)2).Value;
		sprite.Draw(texture, center, (Rectangle?)null, Color.White, npc.rotation, Utils.Size(texture) * 0.5f, npc.scale, (SpriteEffects)0, 0f);
		DrawLimbs(npc, sprite, center + Utils.RotatedBy(new Vector2(-21f, 29f), (double)npc.rotation, default(Vector2)) * npc.scale, lightColor, limb1, limb2, glow, left: true, limbPos[4] - screenPosition);
		DrawLimbs(npc, sprite, center + Utils.RotatedBy(new Vector2(21f, 29f), (double)npc.rotation, default(Vector2)) * npc.scale, lightColor, limb1, limb2, glow, left: false, limbPos[5] - screenPosition);
		originalPos = ((Entity)npc).position;
		((Entity)npc).position = -Utils.Size(texture);
		return false;
	}

	public override void PostDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Vector2? val = originalPos;
		if (val.HasValue)
		{
			Vector2 v = val.GetValueOrDefault();
			((Entity)npc).position = v;
		}
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 0)
		{
			for (int i = 0; i < npc.localAI.Length; i++)
			{
				binaryWriter.Write(npc.localAI[i]);
			}
			for (int j = 0; j < limbPos.Length; j++)
			{
				Utils.WriteVector2(binaryWriter, limbPos[j]);
			}
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 0)
		{
			for (int i = 0; i < npc.localAI.Length; i++)
			{
				npc.localAI[i] = binaryReader.ReadSingle();
			}
			for (int j = 0; j < limbPos.Length; j++)
			{
				limbPos[j] = Utils.ReadVector2(binaryReader);
			}
		}
	}
}
