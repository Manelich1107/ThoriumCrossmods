using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.Projectiles.Boss;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class AbyssionRework : GlobalNPC
{
	public static int SpitDamage = 28;

	public static int SpitDamage2 = 34;

	public static int StrikeDamage = 37;

	public static int BubbleDamage = 33;

	public static int BubbleDamage2 = 30;

	public static int WhirlpoolDamage = 32;

	public static int WhirlpoolDamage2 = 40;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().abyssion;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!(npc.ModNPC is ForgottenOne) && !(npc.ModNPC is ForgottenOneCracked))
		{
			return npc.ModNPC is ForgottenOneReleased;
		}
		return true;
	}

	public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumRework.Disabled)
		{
			npc.defDefense = 50;
			((Entity)npc).Size = new Vector2(96f);
		}
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (ThoriumRework.Disabled)
		{
			return;
		}
		SpitDamage = 28;
		SpitDamage2 = 34;
		StrikeDamage = 37;
		BubbleDamage = 30;
		BubbleDamage2 = 33;
		WhirlpoolDamage = 32;
		WhirlpoolDamage2 = 40;
		Mod Calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref Calamity))
		{
			return;
		}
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
			SpitDamage *= 3;
			SpitDamage2 *= 3;
			StrikeDamage *= 2;
			BubbleDamage *= 2;
			BubbleDamage2 *= 2;
			WhirlpoolDamage *= 3;
			WhirlpoolDamage2 *= 3;
			return;
		}
		obj = Calamity.Call(new object[2] { "GetDifficultyActive", "Death" });
		bool b3 = default(bool);
		int num2;
		if (obj is bool)
		{
			b3 = (bool)obj;
			num2 = 1;
		}
		else
		{
			num2 = 0;
		}
		if (((uint)num2 & (b3 ? 1u : 0u)) != 0)
		{
			SpitDamage += 3;
			SpitDamage2 += 3;
			StrikeDamage += 2;
			BubbleDamage += 2;
			BubbleDamage2 += 2;
			WhirlpoolDamage += 3;
			WhirlpoolDamage2 += 3;
			return;
		}
		obj = Calamity.Call(new object[2] { "GetDifficultyActive", "Revengeance" });
		bool b4 = default(bool);
		int num3;
		if (obj is bool)
		{
			b4 = (bool)obj;
			num3 = 1;
		}
		else
		{
			num3 = 0;
		}
		if (((uint)num3 & (b4 ? 1u : 0u)) != 0)
		{
			SpitDamage++;
			SpitDamage2++;
			StrikeDamage++;
			BubbleDamage++;
			BubbleDamage2++;
			WhirlpoolDamage++;
			WhirlpoolDamage2++;
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_1260: Unknown result type (might be due to invalid IL or missing references)
		//IL_1265: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected O, but got Unknown
		//IL_12ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_291a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1543: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_132d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1333: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2981: Unknown result type (might be due to invalid IL or missing references)
		//IL_15aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_135d: Unknown result type (might be due to invalid IL or missing references)
		//IL_138f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1395: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1672: Unknown result type (might be due to invalid IL or missing references)
		//IL_1677: Unknown result type (might be due to invalid IL or missing references)
		//IL_1679: Unknown result type (might be due to invalid IL or missing references)
		//IL_167c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1681: Unknown result type (might be due to invalid IL or missing references)
		//IL_1686: Unknown result type (might be due to invalid IL or missing references)
		//IL_168b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1690: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1704: Unknown result type (might be due to invalid IL or missing references)
		//IL_170e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1713: Unknown result type (might be due to invalid IL or missing references)
		//IL_1719: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_174e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1758: Unknown result type (might be due to invalid IL or missing references)
		//IL_175d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_17da: Unknown result type (might be due to invalid IL or missing references)
		//IL_17df: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1801: Unknown result type (might be due to invalid IL or missing references)
		//IL_1806: Unknown result type (might be due to invalid IL or missing references)
		//IL_179e: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_275f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2758: Unknown result type (might be due to invalid IL or missing references)
		//IL_181a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1821: Unknown result type (might be due to invalid IL or missing references)
		//IL_1826: Unknown result type (might be due to invalid IL or missing references)
		//IL_182c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dae: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e57: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2163: Unknown result type (might be due to invalid IL or missing references)
		//IL_2168: Unknown result type (might be due to invalid IL or missing references)
		//IL_2170: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_300b: Unknown result type (might be due to invalid IL or missing references)
		//IL_323b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3240: Unknown result type (might be due to invalid IL or missing references)
		//IL_3245: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18da: Unknown result type (might be due to invalid IL or missing references)
		//IL_18df: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_222f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2239: Unknown result type (might be due to invalid IL or missing references)
		//IL_223e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2249: Unknown result type (might be due to invalid IL or missing references)
		//IL_224e: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_3116: Unknown result type (might be due to invalid IL or missing references)
		//IL_3120: Unknown result type (might be due to invalid IL or missing references)
		//IL_312a: Unknown result type (might be due to invalid IL or missing references)
		//IL_312f: Unknown result type (might be due to invalid IL or missing references)
		//IL_313a: Unknown result type (might be due to invalid IL or missing references)
		//IL_313d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3142: Unknown result type (might be due to invalid IL or missing references)
		//IL_3160: Unknown result type (might be due to invalid IL or missing references)
		//IL_3165: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_32fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3303: Unknown result type (might be due to invalid IL or missing references)
		//IL_3308: Unknown result type (might be due to invalid IL or missing references)
		//IL_330d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3314: Unknown result type (might be due to invalid IL or missing references)
		//IL_331e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3323: Unknown result type (might be due to invalid IL or missing references)
		//IL_3289: Unknown result type (might be due to invalid IL or missing references)
		//IL_328b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3292: Unknown result type (might be due to invalid IL or missing references)
		//IL_3297: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_186f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1883: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2201: Unknown result type (might be due to invalid IL or missing references)
		//IL_2197: Unknown result type (might be due to invalid IL or missing references)
		//IL_219d: Unknown result type (might be due to invalid IL or missing references)
		//IL_219f: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_21cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2685: Unknown result type (might be due to invalid IL or missing references)
		//IL_268a: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24da: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ece: Unknown result type (might be due to invalid IL or missing references)
		//IL_2edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3337: Unknown result type (might be due to invalid IL or missing references)
		//IL_333e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3343: Unknown result type (might be due to invalid IL or missing references)
		//IL_3349: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2126: Unknown result type (might be due to invalid IL or missing references)
		//IL_2130: Unknown result type (might be due to invalid IL or missing references)
		//IL_2135: Unknown result type (might be due to invalid IL or missing references)
		//IL_2022: Unknown result type (might be due to invalid IL or missing references)
		//IL_2027: Unknown result type (might be due to invalid IL or missing references)
		//IL_2031: Unknown result type (might be due to invalid IL or missing references)
		//IL_2036: Unknown result type (might be due to invalid IL or missing references)
		//IL_203b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2044: Unknown result type (might be due to invalid IL or missing references)
		//IL_204e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2053: Unknown result type (might be due to invalid IL or missing references)
		//IL_2058: Unknown result type (might be due to invalid IL or missing references)
		//IL_205f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2704: Unknown result type (might be due to invalid IL or missing references)
		//IL_270e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_31a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_31e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_31e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3876: Unknown result type (might be due to invalid IL or missing references)
		//IL_3887: Unknown result type (might be due to invalid IL or missing references)
		//IL_3898: Unknown result type (might be due to invalid IL or missing references)
		//IL_389d: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_38b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_38b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_38cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_38dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_37a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_37aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_3afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19df: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_3547: Unknown result type (might be due to invalid IL or missing references)
		//IL_3557: Unknown result type (might be due to invalid IL or missing references)
		//IL_3561: Unknown result type (might be due to invalid IL or missing references)
		//IL_3566: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_33dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3402: Unknown result type (might be due to invalid IL or missing references)
		//IL_365e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3663: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c96: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4054: Unknown result type (might be due to invalid IL or missing references)
		//IL_4080: Unknown result type (might be due to invalid IL or missing references)
		//IL_408a: Unknown result type (might be due to invalid IL or missing references)
		//IL_408f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20de: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_210b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2112: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_338c: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_3909: Unknown result type (might be due to invalid IL or missing references)
		//IL_390e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3918: Unknown result type (might be due to invalid IL or missing references)
		//IL_391d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3922: Unknown result type (might be due to invalid IL or missing references)
		//IL_392b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3935: Unknown result type (might be due to invalid IL or missing references)
		//IL_393a: Unknown result type (might be due to invalid IL or missing references)
		//IL_393f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3946: Unknown result type (might be due to invalid IL or missing references)
		//IL_37dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_37e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_37e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_25de: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_25fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_260a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2610: Unknown result type (might be due to invalid IL or missing references)
		//IL_2612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_375e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3763: Unknown result type (might be due to invalid IL or missing references)
		//IL_372e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_193b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1940: Unknown result type (might be due to invalid IL or missing references)
		//IL_194a: Unknown result type (might be due to invalid IL or missing references)
		//IL_194f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1954: Unknown result type (might be due to invalid IL or missing references)
		//IL_1968: Unknown result type (might be due to invalid IL or missing references)
		//IL_196e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1970: Unknown result type (might be due to invalid IL or missing references)
		//IL_1982: Unknown result type (might be due to invalid IL or missing references)
		//IL_198c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3507: Unknown result type (might be due to invalid IL or missing references)
		//IL_350c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3513: Unknown result type (might be due to invalid IL or missing references)
		//IL_3518: Unknown result type (might be due to invalid IL or missing references)
		//IL_351d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3524: Unknown result type (might be due to invalid IL or missing references)
		//IL_352e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3533: Unknown result type (might be due to invalid IL or missing references)
		//IL_3539: Unknown result type (might be due to invalid IL or missing references)
		//IL_39af: Unknown result type (might be due to invalid IL or missing references)
		//IL_39b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_39be: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_39d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_39db: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_39fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3804: Unknown result type (might be due to invalid IL or missing references)
		//IL_3809: Unknown result type (might be due to invalid IL or missing references)
		//IL_380d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3812: Unknown result type (might be due to invalid IL or missing references)
		//IL_3815: Unknown result type (might be due to invalid IL or missing references)
		//IL_381a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3824: Unknown result type (might be due to invalid IL or missing references)
		//IL_3829: Unknown result type (might be due to invalid IL or missing references)
		//IL_382e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3835: Unknown result type (might be due to invalid IL or missing references)
		//IL_383f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3844: Unknown result type (might be due to invalid IL or missing references)
		//IL_384a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2633: Unknown result type (might be due to invalid IL or missing references)
		//IL_2647: Unknown result type (might be due to invalid IL or missing references)
		//IL_264c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3458: Unknown result type (might be due to invalid IL or missing references)
		//IL_345d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3467: Unknown result type (might be due to invalid IL or missing references)
		//IL_346c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3471: Unknown result type (might be due to invalid IL or missing references)
		//IL_3485: Unknown result type (might be due to invalid IL or missing references)
		//IL_348b: Unknown result type (might be due to invalid IL or missing references)
		//IL_348d: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_34aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_237a: Unknown result type (might be due to invalid IL or missing references)
		//IL_237f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2389: Unknown result type (might be due to invalid IL or missing references)
		//IL_238e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23da: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_240f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2423: Unknown result type (might be due to invalid IL or missing references)
		//IL_2430: Unknown result type (might be due to invalid IL or missing references)
		//IL_2435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1019: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2464: Unknown result type (might be due to invalid IL or missing references)
		//IL_105d: Unknown result type (might be due to invalid IL or missing references)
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
		int apparitionDamage = npc.damage / 2;
		if (Main.masterMode)
		{
			apparitionDamage /= 3;
		}
		else if (Main.expertMode)
		{
			apparitionDamage /= 2;
		}
		ModNPC modNPC = npc.ModNPC;
		ForgottenOne abyssion1 = (ForgottenOne)(object)((modNPC is ForgottenOne) ? modNPC : null);
		if (abyssion1 != null)
		{
			if (Main.expertMode ? ((double)npc.life <= (double)npc.lifeMax * 0.66) : ((double)npc.life <= (double)npc.lifeMax * 0.5))
			{
				if (!abyssion1.broadcasted)
				{
					Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, Vector2.UnitY, 16f, 8f, 60, 1600f, "Abyssion Cracks"));
					if (Main.netMode == 2)
					{
						ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.ThoriumMod.Announcements.ExpertForgottenOne1", Array.Empty<object>()), new Color(175, 75, 255), -1);
					}
					else if (Main.netMode == 0)
					{
						Main.NewText((object)Language.GetTextValue("Mods.ThoriumMod.Announcements.ExpertForgottenOne1"), (Color?)new Color(175, 75, 255));
					}
					abyssion1.broadcasted = true;
				}
				for (int l = 0; l < 15; l++)
				{
					Main.dust[Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 39, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 2.5f)].noGravity = true;
				}
				for (int m = 0; m < 10; m++)
				{
					Main.dust[Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 37, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f)].noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				int currentLife = npc.life;
				float currentRotation = npc.rotation;
				float[] prevAI = new float[4]
				{
					npc.ai[0],
					npc.ai[1],
					npc.ai[2],
					npc.ai[3]
				};
				npc.Transform(ModContent.NPCType<ForgottenOneCracked>());
				if (prevAI[0] == 1f)
				{
					npc.ai[0] = 1f;
					npc.ai[1] = prevAI[1];
				}
				else if (prevAI[0] == 2f)
				{
					npc.ai[0] = 5f;
					npc.ai[1] = prevAI[1];
					npc.ai[2] = prevAI[2];
					npc.ai[3] = prevAI[3];
				}
				else if (prevAI[0] == 3f)
				{
					npc.ai[0] = 4f;
					npc.ai[1] = prevAI[1];
					npc.ai[2] = prevAI[2];
				}
				npc.rotation = currentRotation;
				if (Main.netMode == 2)
				{
					npc.life = currentLife;
					NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				if (Main.netMode != 1)
				{
					for (int i = 0; i < 5; i++)
					{
						int s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X + Main.rand.Next(-((Entity)npc).width, ((Entity)npc).width + 1) / 2, (int)((Entity)npc).Center.Y + Main.rand.Next(-((Entity)npc).height, ((Entity)npc).height + 1) / 2, ModContent.NPCType<AbyssalSpawn>(), 0, 0f, 0f, 0f, 0f, 0);
						((Entity)Main.npc[s]).velocity = (((Entity)Main.npc[s]).Center - ((Entity)npc).Center) * 0.1f;
						if (Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
				return false;
			}
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
				{
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					npc.alpha = (int)MathHelper.Lerp(255f, 0f, (float)npc.timeLeft * 0.05f);
					return false;
				}
			}
			if (!bossRush && !Main.player[npc.target].InModBiome((ModBiome)(object)ModContent.GetInstance<DepthsBiome>()))
			{
				abyssion1.enrageTimer++;
			}
			else if (abyssion1.enrageTimer > 0)
			{
				abyssion1.enrageTimer--;
			}
			if (abyssion1.enrageTimer > 300)
			{
				abyssion1.enraged = true;
				abyssion1.enrageTimer = 300;
			}
			else
			{
				abyssion1.enraged = bossRush;
			}
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = Vector2.Normalize(targetPos - ((Entity)npc).Center);
			float rotation = Utils.ToRotation(shootDir);
			float rotationSpeed = 0.1f;
			float num5 = npc.ai[0];
			if (num5 != 0f)
			{
				if (num5 != 1f)
				{
					if (num5 != 2f)
					{
						if (num5 == 3f)
						{
							if (npc.ai[1] < 90f)
							{
								((Entity)npc).velocity = ((Entity)npc).velocity + Utils.RotatedBy(shootDir, (double)((float)Math.PI / 4f * ((((Entity)npc).Distance(targetPos) < 320f) ? 2.25f : 0.75f) * npc.ai[2]), default(Vector2)) * 0.35f;
								((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
								rotation = Utils.ToRotation(((Entity)npc).velocity);
							}
							else
							{
								if (npc.ai[1] == 90f && Main.netMode != 1)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
								}
								((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
								shootDir = Utils.ToRotationVector2(npc.rotation);
							}
							abyssion1.shielding = npc.ai[1] > 120f && npc.ai[1] < 180f;
							if ((npc.ai[1] += 1f) > 240f)
							{
								npc.ai[0] = 0f;
								npc.ai[1] = 0f;
								((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
							else if (Main.netMode != 1 && npc.ai[1] > 120f && npc.ai[1] % ((npc.ai[1] < 180f) ? 3f : 15f) == 0f)
							{
								for (int j = -1; j <= 1; j++)
								{
									if ((npc.ai[1] < 180f) ? ((byte)j != 0) : (j == 0))
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 2f + Utils.RotatedBy(shootDir, (double)((float)Math.PI / 4f * ((j == 0) ? 0.4f : 0.7f) * (float)j), default(Vector2)) * (float)((Entity)npc).width * 0.4f, Utils.RotatedBy(shootDir, (double)((float)j * ((float)Math.PI / 4f)), default(Vector2)) * ((j == 0) ? 16f : 4f) + Utils.NextVector2Circular(Main.rand, 1f, 1f) * (float)Math.Abs(j), (j != 0) ? ModContent.ProjectileType<AbyssBubble2>() : (abyssion1.enraged ? ModContent.ProjectileType<ForgottenOneSpit2>() : ModContent.ProjectileType<ForgottenOneSpit>()), SpitDamage, 0f, Main.myPlayer, (j != 0) ? Utils.ToRotation(shootDir) : 0f, 0f, 0f);
									}
								}
							}
						}
					}
					else
					{
						if (npc.ai[1] == 0f)
						{
							shootDir = Utils.ToRotationVector2(npc.rotation);
							npc.ai[2] = npc.rotation;
							if (Main.netMode != 1)
							{
								npc.ai[3] = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 2f, shootDir * 10f, ModContent.ProjectileType<Whirlpool>(), WhirlpoolDamage, 0f, Main.myPlayer, (float)(((Entity)npc).whoAmI + 1), 120f, Main.expertMode ? 4f : 2f) + 1;
								npc.netUpdate = true;
							}
						}
						else if (npc.ai[1] < 90f && npc.ai[1] % 6f == 0f && Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(((Entity)npc).width * Main.rand.Next(5, 21)) * -0.01f, (float)(((npc.ai[1] % 12f == 0f) ? 1 : (-1)) * ((Entity)npc).height) * 0.5f), (double)npc.rotation, default(Vector2)) - Vector2.UnitY * 2f, Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * (float)((npc.ai[1] % 12f == 0f) ? 10 : (-10)) + Utils.NextVector2Circular(Main.rand, 2f, 2f), ModContent.ProjectileType<ForgottenOneSpit2>(), SpitDamage, 0f, Main.myPlayer, 0f, 0f, npc.ai[3]);
						}
						shootDir = Utils.ToRotationVector2(npc.ai[2]);
						rotation = npc.ai[2];
						abyssion1.shielding = npc.ai[1] < 90f;
						if ((npc.ai[1] += 1f) > 240f)
						{
							npc.ai[0] += 1f;
							npc.ai[1] = 0f;
							npc.ai[2] = ((!Utils.NextBool(Main.rand)) ? 1 : (-1));
							npc.ai[3] = 0f;
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							npc.TargetClosest(true);
							npc.netUpdate = true;
						}
					}
				}
				else
				{
					float atkAdj = npc.ai[1] % 300f;
					if (atkAdj == 0f && Main.netMode != 1)
					{
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
					}
					if (atkAdj < 60f)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity - shootDir * 0.13f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
					}
					else if (atkAdj == 60f)
					{
						((Entity)npc).velocity = shootDir * 16f;
						rotation = Utils.ToRotation(((Entity)npc).velocity);
						npc.netUpdate = true;
					}
					else if (atkAdj < 120f)
					{
						abyssion1.shielding = true;
						if (Main.netMode != 1 && atkAdj % 3f == 0f)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2Circular(Main.rand, 8f, 8f), ModContent.ProjectileType<AbyssBubble>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * 0.21f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.99f;
						rotation = Utils.ToRotation(((Entity)npc).velocity);
					}
					else if (atkAdj < 240f)
					{
						abyssion1.shielding = false;
						((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * 0.03f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
						rotation = Utils.ToRotation(((Entity)npc).velocity);
					}
					else
					{
						rotation = Utils.ToRotation(shootDir);
						((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * 6f;
					}
					if ((npc.ai[1] += 1f) > 900f)
					{
						npc.ai[0] += 1f;
						npc.ai[1] = 0f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
				}
			}
			else
			{
				rotation = Utils.ToRotation(shootDir);
				((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * 6f;
				if (((Entity)npc).Distance(targetPos) < (abyssion1.enraged ? 640f : 320f))
				{
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
					npc.TargetClosest(true);
					npc.netUpdate = true;
				}
			}
			npc.defense = 60;
			if (abyssion1.enraged || abyssion1.shielding)
			{
				npc.defense *= 4;
			}
			npc.HitSound = (abyssion1.shielding ? SoundID.DD2_WitherBeastHurt : SoundID.NPCHit3);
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
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			ForgottenOneCracked abyssion2 = (ForgottenOneCracked)(object)((modNPC2 is ForgottenOneCracked) ? modNPC2 : null);
			if (abyssion2 != null)
			{
				if (Main.expertMode && (double)npc.life <= (double)npc.lifeMax * 0.33)
				{
					if (!abyssion2.broadcasted)
					{
						Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, Vector2.UnitY, 16f, 8f, 60, 1600f, "Abyssion Cracks"));
						if (Main.netMode == 2)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.ThoriumMod.Announcements.ExpertForgottenOne2", Array.Empty<object>()), new Color(175, 75, 255), -1);
						}
						else if (Main.netMode == 0)
						{
							Main.NewText((object)Language.GetTextValue("Mods.ThoriumMod.Announcements.ExpertForgottenOne2"), (Color?)new Color(175, 75, 255));
						}
						abyssion2.broadcasted = true;
					}
					for (int k = 0; k < 15; k++)
					{
						Main.dust[Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 39, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 2.5f)].noGravity = true;
					}
					for (int n = 0; n < 10; n++)
					{
						Main.dust[Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 37, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f)].noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					int currentLife2 = npc.life;
					float currentRotation2 = npc.rotation;
					float[] prevAI2 = new float[4]
					{
						npc.ai[0],
						npc.ai[1],
						npc.ai[2],
						npc.ai[3]
					};
					npc.Transform(ModContent.NPCType<ForgottenOneReleased>());
					if (prevAI2[0] == 1f)
					{
						npc.ai[0] = 4f;
						npc.ai[1] = (int)(prevAI2[1] / 900f * 630f);
					}
					else if (prevAI2[0] == 2f)
					{
						npc.ai[0] = 7f;
						npc.ai[1] = prevAI2[1];
						npc.ai[2] = prevAI2[2];
					}
					else if (prevAI2[0] == 3f)
					{
						npc.ai[0] = 5f;
						npc.ai[1] = (int)(prevAI2[1] / 720f * 480f);
						npc.ai[2] = prevAI2[2];
					}
					npc.rotation = currentRotation2;
					if (Main.netMode == 2)
					{
						npc.life = currentLife2;
						NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
					return false;
				}
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
				{
					npc.TargetClosest(true);
					if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
					{
						if (npc.timeLeft > 20)
						{
							npc.timeLeft = 20;
						}
						npc.alpha = (int)MathHelper.Lerp(255f, 0f, (float)npc.timeLeft * 0.05f);
						return false;
					}
				}
				if (!bossRush && !Main.player[npc.target].InModBiome((ModBiome)(object)ModContent.GetInstance<DepthsBiome>()))
				{
					abyssion2.enrageTimer++;
				}
				else if (abyssion2.enrageTimer > 0)
				{
					abyssion2.enrageTimer--;
				}
				if (abyssion2.enrageTimer > 300)
				{
					abyssion2.enraged = true;
					abyssion2.enrageTimer = 300;
				}
				else
				{
					abyssion2.enraged = bossRush;
				}
				Vector2 targetPos2 = ((Entity)Main.player[npc.target]).Center;
				Vector2 shootDir2 = Vector2.Normalize(targetPos2 - ((Entity)npc).Center);
				bool autoSnap = true;
				float rotation2 = Utils.ToRotation(shootDir2);
				float rotationSpeed2 = 0.1f;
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
									if (num5 == 5f)
									{
										if (npc.ai[1] == 0f)
										{
											shootDir2 = Utils.ToRotationVector2(npc.rotation);
											npc.ai[2] = npc.rotation;
											if (Main.netMode != 1)
											{
												npc.ai[3] = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 2f, shootDir2 * 10f, ModContent.ProjectileType<Whirlpool>(), WhirlpoolDamage, 0f, Main.myPlayer, (float)(((Entity)npc).whoAmI + 1), 120f, Main.expertMode ? 4f : 2f) + 1;
												npc.netUpdate = true;
											}
										}
										else if (npc.ai[1] < 90f && npc.ai[1] % 6f == 0f && Main.netMode != 1)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(((Entity)npc).width * Main.rand.Next(5, 21)) * -0.01f, (float)(((npc.ai[1] % 12f == 0f) ? 1 : (-1)) * ((Entity)npc).height) * 0.5f), (double)npc.rotation, default(Vector2)) - Vector2.UnitY * 2f, Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * (float)((npc.ai[1] % 12f == 0f) ? 10 : (-10)) + Utils.NextVector2Circular(Main.rand, 2f, 2f), ModContent.ProjectileType<ForgottenOneSpit2>(), SpitDamage, 0f, Main.myPlayer, 0f, 0f, npc.ai[3]);
										}
										shootDir2 = Utils.ToRotationVector2(npc.ai[2]);
										rotation2 = npc.ai[2];
										abyssion2.shielding = npc.ai[1] < 90f;
										if ((npc.ai[1] += 1f) > 240f)
										{
											npc.ai[0] = 0f;
											npc.ai[1] = 0f;
											npc.ai[2] = 0f;
											npc.ai[3] = 0f;
											((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
											npc.TargetClosest(true);
											npc.netUpdate = true;
										}
									}
								}
								else
								{
									if (npc.ai[1] < 90f)
									{
										((Entity)npc).velocity = ((Entity)npc).velocity + Utils.RotatedBy(shootDir2, (double)((float)Math.PI / 4f * ((((Entity)npc).Distance(targetPos2) < 320f) ? 2.25f : 0.75f) * npc.ai[2]), default(Vector2)) * 0.35f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
										rotation2 = Utils.ToRotation(((Entity)npc).velocity);
									}
									else
									{
										if (npc.ai[1] == 90f && Main.netMode != 1)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
										}
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
										shootDir2 = Utils.ToRotationVector2(npc.rotation);
									}
									abyssion2.shielding = npc.ai[1] > 120f && npc.ai[1] < 180f;
									if ((npc.ai[1] += 1f) > 240f)
									{
										npc.ai[0] = 0f;
										npc.ai[1] = 0f;
										npc.localAI[0] += 1f;
										npc.localAI[1] = 0f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
										npc.TargetClosest(true);
										npc.netUpdate = true;
									}
									else if (Main.netMode != 1 && npc.ai[1] > 120f && npc.ai[1] % ((npc.ai[1] < 180f) ? 3f : 15f) == 0f)
									{
										for (int num6 = -1; num6 <= 1; num6++)
										{
											if ((npc.ai[1] < 180f) ? ((byte)num6 != 0) : (num6 == 0))
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f + Utils.RotatedBy(shootDir2, (double)((float)Math.PI / 4f * ((num6 == 0) ? 0.4f : 0.7f) * (float)num6), default(Vector2)) * (float)((Entity)npc).width * 0.4f, Utils.RotatedBy(shootDir2, (double)((float)num6 * ((float)Math.PI / 4f)), default(Vector2)) * ((num6 != 0) ? 4f : (legendaryMode ? 16f : 8f)) + Utils.NextVector2Circular(Main.rand, 1f, 1f) * (float)Math.Abs(num6), (num6 != 0) ? ModContent.ProjectileType<AbyssBubble2>() : ModContent.ProjectileType<AquaRipple>(), BubbleDamage, 0f, Main.myPlayer, (num6 != 0) ? Utils.ToRotation(shootDir2) : 0f, 0f, 0f);
											}
										}
									}
								}
							}
							else
							{
								float atkAdj2 = npc.ai[1] % 180f;
								if (npc.ai[1] < 720f && atkAdj2 == 0f && Main.netMode != 1)
								{
									npc.ai[2] = (Utils.NextBool(Main.rand) ? 1 : (-1));
									npc.netUpdate = true;
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
								}
								if ((npc.ai[1] += 1f) > 720f)
								{
									abyssion2.shielding = false;
									npc.ai[0] = 0f;
									npc.ai[1] = 0f;
									npc.ai[2] = 0f;
									npc.localAI[0] = 0f;
									npc.localAI[1] += 1f;
									npc.TargetClosest(true);
									npc.netUpdate = true;
									if (Main.netMode != 1)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
									}
								}
								else if (atkAdj2 < 120f)
								{
									abyssion2.shielding = false;
									targetPos2 -= Utils.RotatedBy(Vector2.Normalize(targetPos2 - ((Entity)npc).Center), (double)(npc.ai[2] * (abyssion2.enraged ? 0.9f : 0.45f)), default(Vector2)) * (abyssion2.enraged ? 240f : 320f);
									((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos2 - ((Entity)npc).Center) * 0.01f;
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
									rotation2 = Utils.ToRotation(((Entity)npc).velocity);
									rotationSpeed2 = 0.5f;
								}
								else
								{
									abyssion2.shielding = true;
									rotation2 = Utils.ToRotation(((Entity)Main.player[npc.target]).Center + (((Entity)Main.player[npc.target]).position - ((Entity)Main.player[npc.target]).oldPosition) * 16f - (((Entity)npc).Center - Vector2.UnitY * 8f));
									shootDir2 = Utils.ToRotationVector2(npc.rotation);
									if (Main.netMode != 1 && atkAdj2 % 6f == 0f)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f + shootDir2 * (float)((Entity)npc).width * 0.4f, shootDir2 * 16f, abyssion2.enraged ? ModContent.ProjectileType<ForgottenOneSpit2>() : ModContent.ProjectileType<ForgottenOneSpit>(), SpitDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
									if (masterMode && Main.netMode != 1 && atkAdj2 == 132f)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f + shootDir2 * (float)((Entity)npc).width * 0.4f, Vector2.Zero, ModContent.ProjectileType<AbyssalStrike>(), StrikeDamage, 0f, Main.myPlayer, targetPos2.X, targetPos2.Y, 0f);
									}
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.8f;
									if (!abyssion2.enraged)
									{
										rotationSpeed2 = 0.04f;
									}
									autoSnap = false;
								}
							}
						}
						else
						{
							if (npc.ai[2] != 0f)
							{
								targetPos2.X += npc.ai[2] * 540f;
								targetPos2.Y += 420f + (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI) * 60f;
								Vector2 where = targetPos2 - ((Entity)npc).Center;
								((Entity)npc).velocity = ((Entity)npc).velocity + where * 0.005f;
								((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
								rotation2 = Utils.ToRotation(((Entity)npc).velocity);
								rotationSpeed2 += ((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.01f;
								if (((Vector2)(ref ((Entity)npc).velocity)).Length() > 16f)
								{
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
								}
								if (((Vector2)(ref where)).Length() < 80f + Math.Abs(((Entity)Main.player[npc.target]).velocity.X) * 16f)
								{
									npc.ai[2] = 0f - npc.ai[2];
								}
							}
							if (npc.ai[1] > 0f && npc.ai[1] % (float)(masterMode ? 30 : 60) == 0f && Main.netMode != 1)
							{
								for (int num7 = 0; num7 < 16; num7++)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * (float)num7, Utils.NextVector2Circular(Main.rand, 2f, 1f), ModContent.ProjectileType<AbyssBubble>(), BubbleDamage, 0f, Main.myPlayer, 1f, 0f, 0f);
								}
							}
							if ((npc.ai[1] += 1f) > 300f)
							{
								if (npc.localAI[0] > 2f)
								{
									npc.ai[0] = 3f;
								}
								else if (npc.localAI[1] > 2f)
								{
									npc.ai[0] = 4f;
								}
								else
								{
									npc.ai[0] += Main.rand.Next(2) + 1;
								}
								npc.ai[1] = 0f;
								npc.ai[2] = (Utils.NextBool(Main.rand) ? 1 : (-1));
								((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
						}
					}
					else
					{
						float atkAdj2 = npc.ai[1] % 300f;
						if (atkAdj2 == 0f && Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
						}
						if (atkAdj2 < 60f)
						{
							((Entity)npc).velocity = ((Entity)npc).velocity - shootDir2 * 0.13f;
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
						}
						else if (atkAdj2 == 60f)
						{
							((Entity)npc).velocity = shootDir2 * 16f;
							rotation2 = Utils.ToRotation(((Entity)npc).velocity);
							npc.netUpdate = true;
						}
						else if (atkAdj2 < 120f)
						{
							if (Main.netMode != 1 && atkAdj2 % 3f == 0f)
							{
								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2Circular(Main.rand, 8f, 8f), ModContent.ProjectileType<AbyssBubble>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
							((Entity)npc).velocity = ((Entity)npc).velocity + shootDir2 * 0.21f;
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.99f;
							rotation2 = Utils.ToRotation(((Entity)npc).velocity);
						}
						else if (atkAdj2 < 240f)
						{
							int projCount = (legendaryMode ? 36 : (masterMode ? 18 : 12));
							if (atkAdj2 == 120f && Main.netMode != 1)
							{
								for (int num8 = 0; num8 < projCount; num8++)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f, Utils.RotatedBy(Vector2.UnitX, (double)((float)(num8 / projCount) * ((float)Math.PI * 2f)), default(Vector2)) * (float)Main.rand.Next(80) * 0.1f, ModContent.ProjectileType<AbyssBubble2>(), BubbleDamage, 0f, Main.myPlayer, (float)num8 / (float)projCount * ((float)Math.PI * 2f), 0f, 0f);
								}
							}
							((Entity)npc).velocity = ((Entity)npc).velocity + shootDir2 * 0.03f;
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
							rotation2 = Utils.ToRotation(((Entity)npc).velocity);
						}
						else
						{
							rotation2 = Utils.ToRotation(shootDir2);
							((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * 6f;
						}
						if ((npc.ai[1] += 1f) > 900f)
						{
							npc.ai[0] += 1f;
							npc.ai[1] = 0f;
							npc.ai[2] = -Math.Sign(shootDir2.X);
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							npc.TargetClosest(true);
							npc.netUpdate = true;
						}
					}
				}
				else
				{
					rotation2 = Utils.ToRotation(shootDir2);
					((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * 6f;
					if (((Entity)npc).Distance(targetPos2) < 640f)
					{
						npc.ai[0] += 1f;
						npc.ai[1] = 0f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
				}
				npc.defense = 40;
				if (abyssion2.enraged || abyssion2.shielding)
				{
					npc.defense *= 4;
				}
				npc.HitSound = (abyssion2.shielding ? SoundID.DD2_WitherBeastHurt : SoundID.NPCHit3);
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
				if (autoSnap && npc.rotation > rotation2 - rotationSpeed2 && npc.rotation < rotation2 + rotationSpeed2 && npc.rotation != rotation2)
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
				if (autoSnap && npc.rotation > rotation2 - rotationSpeed2 && npc.rotation < rotation2 + rotationSpeed2 && npc.rotation != rotation2)
				{
					npc.rotation = rotation2;
				}
			}
			else
			{
				ModNPC modNPC3 = npc.ModNPC;
				ForgottenOneReleased abyssion3 = (ForgottenOneReleased)(object)((modNPC3 is ForgottenOneReleased) ? modNPC3 : null);
				if (abyssion3 != null)
				{
					if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 4500f * despawnDistanceMultiplier)
					{
						npc.TargetClosest(true);
						if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 4500f * despawnDistanceMultiplier)
						{
							if (npc.timeLeft > 20)
							{
								npc.timeLeft = 20;
							}
							npc.alpha = (int)MathHelper.Lerp(255f, 0f, (float)npc.timeLeft * 0.05f);
							return false;
						}
					}
					if (!bossRush && !Main.player[npc.target].InModBiome((ModBiome)(object)ModContent.GetInstance<DepthsBiome>()))
					{
						abyssion3.enrageTimer++;
					}
					else if (abyssion3.enrageTimer > 0)
					{
						abyssion3.enrageTimer--;
					}
					if (abyssion3.enrageTimer > 300)
					{
						abyssion3.enraged = true;
						abyssion3.enrageTimer = 300;
					}
					else
					{
						abyssion3.enraged = bossRush;
					}
					Vector2 targetPos3 = ((Entity)Main.player[npc.target]).Center;
					Vector2 shootDir3 = Vector2.Normalize(targetPos3 - ((Entity)npc).Center);
					bool autoSnap2 = true;
					float rotation3 = Utils.ToRotation(shootDir3);
					float rotationSpeed3 = 0.1f;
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
										if (num5 != 5f)
										{
											if (num5 != 6f)
											{
												if (num5 == 7f)
												{
													if (npc.ai[2] != 0f)
													{
														targetPos3.X += npc.ai[2] * 540f;
														targetPos3.Y += 420f + (float)Math.Sin(npc.ai[1] / 60f * (float)Math.PI) * 60f;
														Vector2 where2 = targetPos3 - ((Entity)npc).Center;
														((Entity)npc).velocity = ((Entity)npc).velocity + where2 * 0.005f;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
														rotation3 = Utils.ToRotation(((Entity)npc).velocity);
														rotationSpeed3 += ((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.01f;
														if (((Vector2)(ref ((Entity)npc).velocity)).Length() > 16f)
														{
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
														}
														if (((Vector2)(ref where2)).Length() < 80f + Math.Abs(((Entity)Main.player[npc.target]).velocity.X) * 16f)
														{
															npc.ai[2] = 0f - npc.ai[2];
														}
													}
													if (npc.ai[1] > 0f && npc.ai[1] % (float)(masterMode ? 30 : 60) == 0f && Main.netMode != 1)
													{
														for (int num9 = 0; num9 < 16; num9++)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * (float)num9, Utils.NextVector2Circular(Main.rand, 2f, 1f) - Vector2.UnitY * (float)(num9 + 1), ModContent.ProjectileType<AbyssBubble>(), BubbleDamage, 0f, Main.myPlayer, 1f, 0f, 0f);
														}
													}
													if ((npc.ai[1] += 1f) > 300f)
													{
														npc.ai[0] = 1f;
														npc.ai[1] = 0f;
														npc.ai[2] = Utils.ToRotation(shootDir3);
														npc.localAI[2] += 1f;
														npc.localAI[3] = 0f;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
														npc.TargetClosest(true);
														npc.netUpdate = true;
													}
												}
											}
											else
											{
												if (npc.ai[1] < 60f)
												{
													((Entity)npc).velocity = ((Entity)npc).velocity + Utils.RotatedBy(shootDir3, (double)((float)Math.PI / 4f * ((((Entity)npc).Distance(targetPos3) < 320f) ? 2.25f : 0.75f) * npc.ai[2]), default(Vector2)) * 0.35f;
													((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
													rotation3 = Utils.ToRotation(((Entity)npc).velocity);
												}
												else if (npc.ai[1] == 60f && Main.netMode != 1)
												{
													npc.ai[3] = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f, shootDir3 * (abyssion3.enraged ? 4f : 1f), ModContent.ProjectileType<Whirlpool>(), WhirlpoolDamage2, 0f, Main.myPlayer, 0f, 30f, 10f) + 1;
													npc.netUpdate = true;
												}
												else if (npc.ai[3] > 0f)
												{
													Projectile projectile = Main.projectile[(int)npc.ai[3] - 1];
													if (Main.netMode != 1 && npc.ai[1] % (float)(legendaryMode ? 2 : 4) == 0f && npc.ai[1] < 180f)
													{
														Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)projectile).Center + Utils.RotatedBy(shootDir3, (double)((float)Main.rand.Next(-10, 9) * ((float)Math.PI / 4f) * 0.25f), default(Vector2)) * 640f, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<ForgottenOneSpit2>(), SpitDamage2, 0f, Main.myPlayer, 0f, 0f, npc.ai[3]);
													}
													targetPos3 = ((Entity)projectile).Center - Utils.RotatedBy(Vector2.Normalize(((Entity)projectile).Center - ((Entity)npc).Center), (double)((float)((Entity)projectile).direction * 1.5f), default(Vector2)) * 240f;
													((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos3 - ((Entity)npc).Center) * 0.01f;
													((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
													rotation3 = Utils.ToRotation(((Entity)npc).velocity);
													rotationSpeed3 = 0.5f;
													if (!((Entity)projectile).active)
													{
														npc.ai[3] = 0f;
													}
													else if (masterMode)
													{
														((Entity)projectile).velocity = shootDir3 * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
													}
												}
												else
												{
													((Entity)npc).velocity = shootDir3 * 3f;
												}
												if ((npc.ai[1] += 1f) > 240f && npc.ai[3] == 0f)
												{
													if (Utils.NextBool(Main.rand) && npc.localAI[3] < 3f)
													{
														npc.ai[0] += 1f;
													}
													else
													{
														npc.localAI[3] += 1f;
														npc.ai[0] = 1f;
													}
													npc.ai[1] = 0f;
													npc.ai[2] = ((npc.ai[0] == 1f) ? Utils.ToRotation(shootDir3) : ((float)(-Math.Sign(shootDir3.X))));
													npc.ai[3] = 0f;
													npc.localAI[2] = 0f;
													npc.TargetClosest(true);
													npc.netUpdate = true;
												}
											}
										}
										else
										{
											if (npc.alpha > 0)
											{
												npc.alpha -= 17;
											}
											float atkAdj3 = npc.ai[1] % 120f;
											if (atkAdj3 == 0f && Main.netMode != 1)
											{
												npc.ai[2] = (Utils.NextBool(Main.rand) ? 1 : (-1));
												npc.netUpdate = true;
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
											}
											if ((npc.ai[1] += 1f) > 480f)
											{
												abyssion3.shielding = false;
												npc.ai[0] += 1f;
												npc.ai[1] = 0f;
												npc.ai[2] = (Utils.NextBool(Main.rand) ? 1 : (-1));
												if (Utils.NextBool(Main.rand) && npc.localAI[2] < 3f)
												{
													npc.ai[0] += 1f;
													npc.ai[2] = -Math.Sign(shootDir3.X);
												}
												npc.TargetClosest(true);
												npc.netUpdate = true;
												if (Main.netMode != 1)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
												}
											}
											else if (atkAdj3 < 60f)
											{
												abyssion3.shielding = false;
												targetPos3 -= Utils.RotatedBy(Vector2.Normalize(targetPos3 - ((Entity)npc).Center), (double)(npc.ai[2] * (abyssion3.enraged ? 1f : 0.5f)), default(Vector2)) * (abyssion3.enraged ? 240f : 320f);
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos3 - ((Entity)npc).Center) * 0.01f;
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
												rotation3 = Utils.ToRotation(((Entity)npc).velocity);
												rotationSpeed3 = 0.5f;
											}
											else
											{
												abyssion3.shielding = true;
												rotation3 = Utils.ToRotation(((Entity)Main.player[npc.target]).Center + (((Entity)Main.player[npc.target]).position - ((Entity)Main.player[npc.target]).oldPosition) * 16f - (((Entity)npc).Center - Vector2.UnitY * 8f));
												shootDir3 = Utils.ToRotationVector2(npc.rotation);
												if (Main.netMode != 1 && atkAdj3 % 5f == 0f)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f + shootDir3 * (float)((Entity)npc).width * 0.35f, shootDir3 * 16f, abyssion3.enraged ? ModContent.ProjectileType<OldGodSpit2>() : ModContent.ProjectileType<OldGodSpit>(), SpitDamage2, 0f, Main.myPlayer, 0f, 0f, 0f);
												}
												if (Main.netMode != 1 && atkAdj3 % 10f == 0f && atkAdj3 < 90f)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f + shootDir3 * (float)((Entity)npc).width * 0.35f, Vector2.Zero, ModContent.ProjectileType<AbyssalStrike2>(), StrikeDamage, 0f, Main.myPlayer, targetPos3.X, targetPos3.Y, 0f);
												}
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.8f;
												if (!abyssion3.enraged)
												{
													rotationSpeed3 = 0.045f;
												}
												autoSnap2 = false;
											}
										}
									}
									else
									{
										if (npc.alpha > 0)
										{
											npc.alpha -= 17;
										}
										float atkAdj3 = npc.ai[1] % 210f;
										if (atkAdj3 == 0f)
										{
											if (Main.netMode != 1)
											{
												((Entity)npc).Center = targetPos3 - shootDir3 * 640f;
												npc.netUpdate = true;
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
											}
											npc.alpha = 255;
										}
										if (atkAdj3 < 20f)
										{
											((Entity)npc).velocity = ((Entity)npc).velocity - shootDir3 * 0.13f;
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
										}
										else if (atkAdj3 == 20f)
										{
											((Entity)npc).velocity = shootDir3 * 24f;
											rotation3 = Utils.ToRotation(((Entity)npc).velocity);
											npc.netUpdate = true;
										}
										else if (atkAdj3 < 80f)
										{
											if (Main.netMode != 1 && atkAdj3 % 2f == 0f)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2Circular(Main.rand, 8f, 8f), ModContent.ProjectileType<AbyssBubble>(), BubbleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
											}
											((Entity)npc).velocity = ((Entity)npc).velocity + shootDir3 * 0.11f;
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.99f;
											rotation3 = Utils.ToRotation(((Entity)npc).velocity);
										}
										else if (atkAdj3 < 200f)
										{
											int projCount2 = (legendaryMode ? 48 : (masterMode ? 24 : 16));
											if (atkAdj3 == 80f && Main.netMode != 1)
											{
												for (int num10 = 0; num10 < projCount2; num10++)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f, Utils.RotatedBy(Vector2.UnitX, (double)((float)(num10 / projCount2) * ((float)Math.PI * 2f)), default(Vector2)) * (float)Main.rand.Next(1, 80) * 0.1f, ModContent.ProjectileType<AbyssBubble2>(), BubbleDamage2, 0f, Main.myPlayer, (float)Main.rand.Next(-100, 101) * 0.001f + (float)num10 / (float)projCount2 * ((float)Math.PI * 2f), 0f, 0f);
												}
											}
											((Entity)npc).velocity = ((Entity)npc).velocity + shootDir3 * 0.03f;
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
											rotation3 = Utils.ToRotation(((Entity)npc).velocity);
										}
										else
										{
											rotation3 = Utils.ToRotation(shootDir3);
											((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * 6f;
										}
										if ((npc.ai[1] += 1f) > 630f)
										{
											npc.ai[0] += 1f;
											npc.ai[1] = 0f;
											npc.localAI[0] += 1f;
											npc.localAI[1] = 0f;
											((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
											npc.TargetClosest(true);
											npc.netUpdate = true;
										}
									}
								}
								else
								{
									if ((npc.ai[1] += 1f) > 90f)
									{
										npc.ai[0] += 2f;
										npc.ai[1] = 0f;
										npc.ai[2] = 0f;
										npc.localAI[0] = 0f;
										npc.localAI[1] += 1f;
										npc.TargetClosest(true);
										npc.netUpdate = true;
									}
									if (npc.ai[1] >= 60f)
									{
										if (npc.ai[1] == 60f)
										{
											((Entity)npc).velocity = Utils.ToRotationVector2(npc.ai[2]) * 16f;
										}
										npc.rotation = Utils.ToRotation(((Entity)npc).velocity);
									}
									else
									{
										if (npc.ai[1] == 1f && Main.netMode != 1)
										{
											((Entity)npc).Center = targetPos3 - Utils.ToRotationVector2(npc.ai[2]) * 320f;
											npc.rotation = Utils.ToRotation(targetPos3 - ((Entity)npc).Center);
											npc.netUpdate = true;
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 120f, 0f);
											for (int num11 = 1; num11 < 6; num11++)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos3 - Utils.ToRotationVector2(MathHelper.ToRadians(60f * (float)num11) + npc.ai[2]) * 320f, -Utils.ToRotationVector2(MathHelper.ToRadians(60f * (float)num11) + npc.ai[2]), ModContent.ProjectileType<AbyssalApparition>(), apparitionDamage, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 90f, 4f);
											}
										}
										npc.rotation = npc.ai[2];
										((Entity)npc).velocity = -Utils.ToRotationVector2(npc.ai[2]);
									}
								}
							}
							else
							{
								shootDir3 = Utils.ToRotationVector2(npc.ai[2]);
								float atkAdj3 = npc.ai[1] % 180f;
								if (atkAdj3 >= 60f)
								{
									if (atkAdj3 == 60f)
									{
										((Entity)npc).velocity = shootDir3 * 12f;
									}
									rotation3 = Utils.ToRotation(((Entity)npc).velocity);
								}
								else if (atkAdj3 == 0f && Main.netMode != 1)
								{
									((Entity)npc).Center = targetPos3 + Utils.NextVector2CircularEdge(Main.rand, 320f, 320f);
									shootDir3 = Vector2.Normalize(targetPos3 - ((Entity)npc).Center);
									npc.rotation = Utils.ToRotation(shootDir3);
									((Entity)npc).velocity = shootDir3 * -2f;
									npc.ai[2] = Utils.ToRotation(shootDir3);
									shootDir3 = Utils.ToRotationVector2(npc.ai[2]);
									npc.netUpdate = true;
									for (int num12 = -4; num12 <= 4; num12++)
									{
										if (num12 != 0)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 8f, Utils.RotatedBy(shootDir3, 1.5707963705062866, default(Vector2)) * (float)num12 * 5f + ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale, ModContent.ProjectileType<AbyssalApparition>(), apparitionDamage, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 180f, 3f);
										}
										else
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 180f, 0f);
										}
									}
								}
								else
								{
									if (atkAdj3 == 0f)
									{
										npc.alpha = 255;
									}
									if (npc.alpha > 0)
									{
										npc.alpha -= 17;
									}
									rotation3 = npc.ai[2];
								}
								if ((npc.ai[1] += 1f) >= 540f)
								{
									npc.ai[0] += 1f;
									npc.ai[1] = 0f;
									npc.ai[2] = Utils.ToRotation(shootDir3);
									npc.TargetClosest(true);
									npc.netUpdate = true;
								}
							}
						}
						else
						{
							if (npc.ai[1] > 105f && npc.alpha < 255)
							{
								npc.alpha += 17;
							}
							if ((npc.ai[1] += 1f) > 120f)
							{
								if (npc.localAI[0] > 2f)
								{
									npc.ai[0] = 2f;
								}
								else if (npc.localAI[1] > 2f)
								{
									npc.ai[0] = 4f;
								}
								else if (Utils.NextBool(Main.rand))
								{
									npc.ai[0] = 4f;
								}
								else
								{
									npc.ai[0] += 1f;
								}
								npc.ai[1] = 0f;
								npc.ai[2] = Utils.ToRotation(shootDir3);
								if (npc.ai[0] == 4f)
								{
									((Entity)npc).Center = targetPos3 + Utils.NextVector2CircularEdge(Main.rand, 640f, 640f);
								}
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
							else
							{
								float velocity = ((Vector2)(ref ((Entity)npc).velocity)).Length();
								((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * velocity;
								if (velocity > 6f)
								{
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
								}
								else if (velocity == 0f)
								{
									((Entity)npc).velocity = Utils.ToRotationVector2(npc.rotation) * 3f;
								}
							}
						}
					}
					else
					{
						if (npc.ai[1] == 0f && Main.netMode != 2)
						{
							int p = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 4f * npc.scale, Main.rgbToHsl(Color.Blue).X, 0f);
							Main.projectile[p].localAI[0] = 1f;
							Main.projectile[p].localAI[1] = 0.85f;
						}
						if ((npc.ai[1] += 1f) > 30f)
						{
							npc.ai[0] += 1f;
							npc.ai[1] = 0f;
							npc.ai[2] = Utils.ToRotation(shootDir3);
							npc.TargetClosest(true);
							npc.netUpdate = true;
							if (Main.netMode != 1)
							{
								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalApparition>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 30f, 0f);
							}
						}
						else
						{
							npc.defense = 200;
						}
					}
					npc.defense = 10;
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
					if (autoSnap2 && npc.rotation > rotation3 - rotationSpeed3 && npc.rotation < rotation3 + rotationSpeed3 && npc.rotation != rotation3)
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
					if (autoSnap2 && npc.rotation > rotation3 - rotationSpeed3 && npc.rotation < rotation3 + rotationSpeed3 && npc.rotation != rotation3)
					{
						npc.rotation = rotation3;
					}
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

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		if (Main.netMode != 0)
		{
			for (int i = 0; i < npc.localAI.Length; i++)
			{
				binaryWriter.Write(npc.localAI[i]);
			}
			binaryWriter.Write(npc.rotation);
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
			npc.rotation = binaryReader.ReadSingle();
		}
	}
}
