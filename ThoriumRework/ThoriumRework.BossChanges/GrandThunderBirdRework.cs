using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.Projectiles.Boss;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class GrandThunderBirdRework : GlobalNPC
{
	public static int GustDamage = 12;

	public static int FlareDamage = 13;

	public static int LightningDamage = 15;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return false;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!(npc.ModNPC is TheGrandThunderBird))
		{
			return npc.ModNPC is StormHatchling;
		}
		return true;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailingMode[ModContent.NPCType<TheGrandThunderBird>()] = 3;
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is TheGrandThunderBird))
		{
			return;
		}
		GustDamage = 12;
		FlareDamage = 13;
		LightningDamage = 15;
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
				GustDamage *= 6;
				FlareDamage *= 6;
				LightningDamage *= 5;
			}
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_20a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ac6: Expected O, but got Unknown
		//IL_44f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_461a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4624: Unknown result type (might be due to invalid IL or missing references)
		//IL_4629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_46b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_46b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_46c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_46c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_4559: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_4be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_46f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4700: Unknown result type (might be due to invalid IL or missing references)
		//IL_470b: Unknown result type (might be due to invalid IL or missing references)
		//IL_46d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_46dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_46e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_46ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_4749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_4916: Unknown result type (might be due to invalid IL or missing references)
		//IL_4919: Unknown result type (might be due to invalid IL or missing references)
		//IL_491e: Unknown result type (might be due to invalid IL or missing references)
		//IL_47d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_47ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_47fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4801: Unknown result type (might be due to invalid IL or missing references)
		//IL_4806: Unknown result type (might be due to invalid IL or missing references)
		//IL_4810: Unknown result type (might be due to invalid IL or missing references)
		//IL_4815: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_4969: Unknown result type (might be due to invalid IL or missing references)
		//IL_496e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4971: Unknown result type (might be due to invalid IL or missing references)
		//IL_4976: Unknown result type (might be due to invalid IL or missing references)
		//IL_4980: Unknown result type (might be due to invalid IL or missing references)
		//IL_4850: Unknown result type (might be due to invalid IL or missing references)
		//IL_485b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4940: Unknown result type (might be due to invalid IL or missing references)
		//IL_4947: Unknown result type (might be due to invalid IL or missing references)
		//IL_4951: Unknown result type (might be due to invalid IL or missing references)
		//IL_4958: Unknown result type (might be due to invalid IL or missing references)
		//IL_495d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4962: Unknown result type (might be due to invalid IL or missing references)
		//IL_48a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_48a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_48af: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_49af: Unknown result type (might be due to invalid IL or missing references)
		//IL_49b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_49b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_49c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_49ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_49cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_139f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1371: Unknown result type (might be due to invalid IL or missing references)
		//IL_1382: Unknown result type (might be due to invalid IL or missing references)
		//IL_1387: Unknown result type (might be due to invalid IL or missing references)
		//IL_138d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1392: Unknown result type (might be due to invalid IL or missing references)
		//IL_1397: Unknown result type (might be due to invalid IL or missing references)
		//IL_139c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1884: Unknown result type (might be due to invalid IL or missing references)
		//IL_24eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18de: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_217a: Unknown result type (might be due to invalid IL or missing references)
		//IL_217f: Unknown result type (might be due to invalid IL or missing references)
		//IL_250f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2514: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1011: Unknown result type (might be due to invalid IL or missing references)
		//IL_1019: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1023: Unknown result type (might be due to invalid IL or missing references)
		//IL_1028: Unknown result type (might be due to invalid IL or missing references)
		//IL_1052: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_108a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1090: Unknown result type (might be due to invalid IL or missing references)
		//IL_1095: Unknown result type (might be due to invalid IL or missing references)
		//IL_109a: Unknown result type (might be due to invalid IL or missing references)
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_21de: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2529: Unknown result type (might be due to invalid IL or missing references)
		//IL_252e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2546: Unknown result type (might be due to invalid IL or missing references)
		//IL_254b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1252: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d51: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2200: Unknown result type (might be due to invalid IL or missing references)
		//IL_220e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2214: Unknown result type (might be due to invalid IL or missing references)
		//IL_2216: Unknown result type (might be due to invalid IL or missing references)
		//IL_2220: Unknown result type (might be due to invalid IL or missing references)
		//IL_222b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2230: Unknown result type (might be due to invalid IL or missing references)
		//IL_2235: Unknown result type (might be due to invalid IL or missing references)
		//IL_224d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2252: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_207b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2085: Unknown result type (might be due to invalid IL or missing references)
		//IL_208a: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1747: Unknown result type (might be due to invalid IL or missing references)
		//IL_1769: Unknown result type (might be due to invalid IL or missing references)
		//IL_1779: Unknown result type (might be due to invalid IL or missing references)
		//IL_177e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1796: Unknown result type (might be due to invalid IL or missing references)
		//IL_179b: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1732: Unknown result type (might be due to invalid IL or missing references)
		//IL_173c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1741: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1701: Unknown result type (might be due to invalid IL or missing references)
		//IL_1706: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_285a: Unknown result type (might be due to invalid IL or missing references)
		//IL_33cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3398: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1643: Unknown result type (might be due to invalid IL or missing references)
		//IL_1648: Unknown result type (might be due to invalid IL or missing references)
		//IL_164d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1677: Unknown result type (might be due to invalid IL or missing references)
		//IL_167d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1694: Unknown result type (might be due to invalid IL or missing references)
		//IL_16af: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1303: Unknown result type (might be due to invalid IL or missing references)
		//IL_1308: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12df: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1943: Unknown result type (might be due to invalid IL or missing references)
		//IL_1948: Unknown result type (might be due to invalid IL or missing references)
		//IL_1972: Unknown result type (might be due to invalid IL or missing references)
		//IL_1978: Unknown result type (might be due to invalid IL or missing references)
		//IL_197a: Unknown result type (might be due to invalid IL or missing references)
		//IL_198e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1998: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_386b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3872: Unknown result type (might be due to invalid IL or missing references)
		//IL_3877: Unknown result type (might be due to invalid IL or missing references)
		//IL_3882: Unknown result type (might be due to invalid IL or missing references)
		//IL_388d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3899: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_383d: Unknown result type (might be due to invalid IL or missing references)
		//IL_384e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3853: Unknown result type (might be due to invalid IL or missing references)
		//IL_3859: Unknown result type (might be due to invalid IL or missing references)
		//IL_385e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3863: Unknown result type (might be due to invalid IL or missing references)
		//IL_3868: Unknown result type (might be due to invalid IL or missing references)
		//IL_350e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3526: Unknown result type (might be due to invalid IL or missing references)
		//IL_352b: Unknown result type (might be due to invalid IL or missing references)
		//IL_353c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3547: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_323d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4116: Unknown result type (might be due to invalid IL or missing references)
		//IL_412e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4133: Unknown result type (might be due to invalid IL or missing references)
		//IL_4144: Unknown result type (might be due to invalid IL or missing references)
		//IL_414f: Unknown result type (might be due to invalid IL or missing references)
		//IL_402c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_151c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1522: Unknown result type (might be due to invalid IL or missing references)
		//IL_153e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1549: Unknown result type (might be due to invalid IL or missing references)
		//IL_155a: Unknown result type (might be due to invalid IL or missing references)
		//IL_155f: Unknown result type (might be due to invalid IL or missing references)
		//IL_157a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1584: Expected O, but got Unknown
		//IL_23ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_23cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f15: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f49: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1483: Unknown result type (might be due to invalid IL or missing references)
		//IL_1488: Unknown result type (might be due to invalid IL or missing references)
		//IL_1490: Unknown result type (might be due to invalid IL or missing references)
		//IL_1495: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_149f: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1594: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_26d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2667: Unknown result type (might be due to invalid IL or missing references)
		//IL_266c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2676: Unknown result type (might be due to invalid IL or missing references)
		//IL_267b: Unknown result type (might be due to invalid IL or missing references)
		//IL_268f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2694: Unknown result type (might be due to invalid IL or missing references)
		//IL_2699: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_288c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3592: Unknown result type (might be due to invalid IL or missing references)
		//IL_359f: Unknown result type (might be due to invalid IL or missing references)
		//IL_35a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_348e: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_345d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3462: Unknown result type (might be due to invalid IL or missing references)
		//IL_3465: Unknown result type (might be due to invalid IL or missing references)
		//IL_346a: Unknown result type (might be due to invalid IL or missing references)
		//IL_347d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3482: Unknown result type (might be due to invalid IL or missing references)
		//IL_3487: Unknown result type (might be due to invalid IL or missing references)
		//IL_419a: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_4071: Unknown result type (might be due to invalid IL or missing references)
		//IL_4085: Unknown result type (might be due to invalid IL or missing references)
		//IL_408b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4095: Unknown result type (might be due to invalid IL or missing references)
		//IL_409a: Unknown result type (might be due to invalid IL or missing references)
		//IL_409f: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_40ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_2373: Unknown result type (might be due to invalid IL or missing references)
		//IL_2377: Unknown result type (might be due to invalid IL or missing references)
		//IL_237c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2381: Unknown result type (might be due to invalid IL or missing references)
		//IL_238b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2390: Unknown result type (might be due to invalid IL or missing references)
		//IL_242b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2430: Unknown result type (might be due to invalid IL or missing references)
		//IL_292b: Unknown result type (might be due to invalid IL or missing references)
		//IL_293e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2943: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2902: Unknown result type (might be due to invalid IL or missing references)
		//IL_2907: Unknown result type (might be due to invalid IL or missing references)
		//IL_291a: Unknown result type (might be due to invalid IL or missing references)
		//IL_291f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2924: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_35fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3603: Unknown result type (might be due to invalid IL or missing references)
		//IL_361a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3635: Unknown result type (might be due to invalid IL or missing references)
		//IL_363b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3640: Unknown result type (might be due to invalid IL or missing references)
		//IL_3645: Unknown result type (might be due to invalid IL or missing references)
		//IL_364a: Unknown result type (might be due to invalid IL or missing references)
		//IL_326f: Unknown result type (might be due to invalid IL or missing references)
		//IL_41bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_41c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_41cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_41d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_41d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_41db: Unknown result type (might be due to invalid IL or missing references)
		//IL_4205: Unknown result type (might be due to invalid IL or missing references)
		//IL_420b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4222: Unknown result type (might be due to invalid IL or missing references)
		//IL_423d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4243: Unknown result type (might be due to invalid IL or missing references)
		//IL_4248: Unknown result type (might be due to invalid IL or missing references)
		//IL_424d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4252: Unknown result type (might be due to invalid IL or missing references)
		//IL_2700: Unknown result type (might be due to invalid IL or missing references)
		//IL_270e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2714: Unknown result type (might be due to invalid IL or missing references)
		//IL_2716: Unknown result type (might be due to invalid IL or missing references)
		//IL_2721: Unknown result type (might be due to invalid IL or missing references)
		//IL_2726: Unknown result type (might be due to invalid IL or missing references)
		//IL_273a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_330e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3321: Unknown result type (might be due to invalid IL or missing references)
		//IL_3326: Unknown result type (might be due to invalid IL or missing references)
		//IL_32dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_32ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_32fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3302: Unknown result type (might be due to invalid IL or missing references)
		//IL_3307: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c88: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_309a: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_30cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_2baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_39ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a50: Expected O, but got Unknown
		//IL_394f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3954: Unknown result type (might be due to invalid IL or missing references)
		//IL_395c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3961: Unknown result type (might be due to invalid IL or missing references)
		//IL_3966: Unknown result type (might be due to invalid IL or missing references)
		//IL_396b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3995: Unknown result type (might be due to invalid IL or missing references)
		//IL_399b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_374e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3760: Unknown result type (might be due to invalid IL or missing references)
		//IL_376e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3774: Unknown result type (might be due to invalid IL or missing references)
		//IL_3776: Unknown result type (might be due to invalid IL or missing references)
		//IL_3781: Unknown result type (might be due to invalid IL or missing references)
		//IL_3786: Unknown result type (might be due to invalid IL or missing references)
		//IL_379a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4356: Unknown result type (might be due to invalid IL or missing references)
		//IL_4368: Unknown result type (might be due to invalid IL or missing references)
		//IL_4376: Unknown result type (might be due to invalid IL or missing references)
		//IL_437c: Unknown result type (might be due to invalid IL or missing references)
		//IL_437e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4389: Unknown result type (might be due to invalid IL or missing references)
		//IL_438e: Unknown result type (might be due to invalid IL or missing references)
		//IL_43a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_2de3: Unknown result type (might be due to invalid IL or missing references)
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
		ModNPC modNPC = npc.ModNPC;
		TheGrandThunderBird bird = (TheGrandThunderBird)(object)((modNPC is TheGrandThunderBird) ? modNPC : null);
		if (bird != null)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y -= 0.3f;
					if (npc.timeLeft > 60)
					{
						npc.timeLeft = 60;
					}
					npc.ai[0] = 0f;
					return false;
				}
			}
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = Vector2.Normalize(targetPos - ((Entity)npc).Center);
			bool insideBlocks = Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height);
			if (npc.ai[0] == 0f && npc.frame.Y == npc.frame.Height * 2 && npc.frameCounter == 0.0)
			{
				SoundEngine.PlaySound(ref SoundID.Item32, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
			}
			if (npc.ai[0] == 0f && npc.localAI[0] < 6f && (npc.ai[2] == 0f || (npc.ai[3] == 2f && npc.ai[2] >= 0f && npc.ai[2] < 120f) || (npc.ai[3] == 3f && npc.ai[2] >= 0f && npc.ai[2] < 120f) || (npc.ai[3] == 5f && npc.ai[2] < 60f) || npc.ai[3] == 1f) && npc.ai[3] < 6f && npc.life < npc.lifeMax / 2)
			{
				npc.ai[2] = 0f;
				npc.ai[3] = 6f;
				npc.TargetClosest(true);
				npc.netUpdate = true;
			}
			else
			{
				float num5 = npc.ai[3];
				if (num5 != 0f)
				{
					if (num5 != 1f)
					{
						SoundStyle dD2_BetsyWindAttack;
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
													if (num5 == 9f)
													{
														if (npc.ai[2] >= 0f && npc.ai[2] < 120f)
														{
															if (npc.ai[2] == 60f)
															{
																npc.ai[1] += 1f;
															}
															float lerp = ((npc.ai[2] > 60f) ? 1f : (npc.ai[2] / 60f));
															if (shootDir.X != 0f)
															{
																targetPos.X -= ((npc.ai[2] > 80f) ? 420f : 320f) * (float)Math.Sign(shootDir.X);
															}
															targetPos.X += ((Entity)Main.player[npc.target]).velocity.X * 32f;
															targetPos.Y -= ((npc.ai[2] > 80f) ? 164f : 64f);
															if (npc.ai[2] < 110f)
															{
																((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp * 0.006f);
															}
															((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp * 0.06f);
															npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
														}
														else if (npc.ai[2] > 180f && npc.ai[2] < 240f)
														{
															if (npc.ai[1] == 0f)
															{
																npc.ai[1] += 1f;
															}
															npc.ai[0] = 0f;
															if (shootDir.X != 0f)
															{
																targetPos.X -= 420f * (float)Math.Sign(((Entity)npc).direction = Math.Sign(shootDir.X));
															}
															targetPos.Y -= 164f;
															((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.01f;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
														}
														else if (npc.ai[2] > 180f)
														{
															if (npc.ai[2] == 240f)
															{
																((Entity)npc).velocity.X = (float)Math.Sign(shootDir.X) * 16f;
															}
															else if (Main.netMode != 1 && npc.ai[2] % 5f == 0f)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2Circular(Main.rand, 3f, 3f) - ((Entity)npc).velocity / 6f + Vector2.UnitY * 2f, ModContent.ProjectileType<ZephyrFeather>(), 11, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
															((Entity)npc).velocity.Y = 0f;
															npc.ai[0] = 9f;
														}
														else
														{
															if (npc.ai[2] % 120f == 0f)
															{
																((Entity)npc).velocity.X = (float)Math.Sign(shootDir.X) * 16f;
																dD2_BetsyWindAttack = SoundID.DD2_BetsyWindAttack;
																((SoundStyle)(ref dD2_BetsyWindAttack)).Pitch = 0.5f;
																SoundEngine.PlaySound(ref dD2_BetsyWindAttack, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
															}
															float time = npc.ai[2] % 120f;
															((Entity)npc).velocity.Y = (float)Math.Cos((float)Math.PI * (time - 120f) / 60f) * 8f;
															for (int i = 0; i < 160; i++)
															{
																if (Collision.SolidCollision(((Entity)npc).Top + new Vector2(-8f, (float)i), 16, 1))
																{
																	int e = Dust.NewDust(((Entity)npc).Top + Vector2.UnitY * (float)i - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
																	Dust obj2 = Main.dust[e];
																	obj2.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 4f) + ((Entity)npc).velocity;
																	Main.dust[e].noGravity = true;
																	break;
																}
															}
															npc.ai[0] = ((time > 115f) ? 6f : ((npc.ai[2] < 240f) ? 9f : 3f));
															if (time > 100f)
															{
																((Entity)npc).velocity.X *= 0.92f;
															}
															else if (npc.ai[2] % 2f == 0f && Main.netMode != 1)
															{
																int spriteHeight = -10;
																switch (bird.frame)
																{
																case 0:
																	spriteHeight -= 2;
																	break;
																case 1:
																	spriteHeight -= 6;
																	break;
																case 2:
																	spriteHeight -= 8;
																	break;
																case 3:
																	spriteHeight -= 10;
																	break;
																case 4:
																	spriteHeight -= 8;
																	break;
																case 5:
																	spriteHeight -= 4;
																	break;
																}
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(18 * npc.spriteDirection), (float)spriteHeight), (double)npc.rotation, default(Vector2)) * npc.scale, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
															}
															if (time > 110f)
															{
																npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.16f);
															}
														}
														if ((npc.ai[2] += 1f) > 300f)
														{
															npc.localAI[1] = npc.localAI[0];
															npc.localAI[0] = npc.ai[3];
															npc.ai[0] = 0f;
															npc.ai[2] = 0f;
															npc.ai[3] = 1f;
															npc.TargetClosest(true);
															npc.netUpdate = true;
														}
													}
												}
												else
												{
													if (npc.ai[2] >= 0f && npc.ai[2] < 120f)
													{
														if (npc.ai[2] == 60f)
														{
															npc.ai[1] += 1f;
														}
														float lerp2 = ((npc.ai[2] > 60f) ? 1f : (npc.ai[2] / 60f));
														if (shootDir.X != 0f)
														{
															targetPos.X -= ((npc.ai[2] > 80f) ? 420f : 320f) * (float)Math.Sign(shootDir.X);
														}
														targetPos.X += ((Entity)Main.player[npc.target]).velocity.X * 32f;
														targetPos.Y -= ((npc.ai[2] > 80f) ? 164f : 64f);
														if (npc.ai[2] < 110f)
														{
															((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp2 * 0.006f);
														}
														((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp2 * 0.06f);
														npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
													}
													else if (npc.ai[2] > 180f && npc.ai[2] < 240f)
													{
														if (npc.ai[1] == 0f)
														{
															npc.ai[1] += 1f;
															((Entity)npc).direction = Math.Sign(shootDir.X);
														}
														npc.ai[0] = 0f;
														float lerp3 = (npc.ai[2] - 180f) / 60f;
														if (shootDir.X != 0f)
														{
															targetPos.X -= 240f * (float)Math.Sign(shootDir.X);
														}
														targetPos.X += ((Entity)Main.player[npc.target]).velocity.X;
														targetPos.Y -= 560f;
														if (npc.ai[2] == 230f)
														{
															((Entity)npc).velocity.Y -= 1f;
														}
														if (npc.ai[2] < 230f)
														{
															((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp3 * 0.006f);
														}
														((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp3 * 0.06f);
														npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
													}
													else if (npc.ai[2] >= 0f && npc.ai[2] < 240f)
													{
														if (npc.ai[2] % 120f == 0f)
														{
															((Entity)npc).velocity.X = (float)Math.Sign(shootDir.X) * 16f;
															dD2_BetsyWindAttack = SoundID.DD2_BetsyWindAttack;
															((SoundStyle)(ref dD2_BetsyWindAttack)).Pitch = 0.5f;
															SoundEngine.PlaySound(ref dD2_BetsyWindAttack, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														}
														float time2 = npc.ai[2] % 120f;
														((Entity)npc).velocity.Y = (float)Math.Cos((float)Math.PI * (time2 - 120f) / 60f) * 8f;
														for (int j = 0; j < 160; j++)
														{
															if (Collision.SolidCollision(((Entity)npc).Top + new Vector2(-8f, (float)j), 16, 1))
															{
																int e2 = Dust.NewDust(((Entity)npc).Top + Vector2.UnitY * (float)j - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
																Dust obj3 = Main.dust[e2];
																obj3.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 4f) + ((Entity)npc).velocity;
																Main.dust[e2].noGravity = true;
																break;
															}
														}
														npc.ai[0] = ((time2 > 115f) ? 6f : ((npc.ai[2] < 240f) ? 9f : 3f));
														if (time2 > 100f)
														{
															((Entity)npc).velocity.X *= 0.92f;
														}
														else if (npc.ai[2] % 2f == 0f && Main.netMode != 1)
														{
															int spriteHeight2 = -10;
															switch (bird.frame)
															{
															case 0:
																spriteHeight2 -= 2;
																break;
															case 1:
																spriteHeight2 -= 6;
																break;
															case 2:
																spriteHeight2 -= 8;
																break;
															case 3:
																spriteHeight2 -= 10;
																break;
															case 4:
																spriteHeight2 -= 8;
																break;
															case 5:
																spriteHeight2 -= 4;
																break;
															}
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(18 * npc.spriteDirection), (float)spriteHeight2), (double)npc.rotation, default(Vector2)) * npc.scale, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
														}
														if (time2 > 110f)
														{
															npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.16f);
														}
													}
													else
													{
														if (npc.ai[2] == 240f)
														{
															if (Math.Abs(((Entity)Main.player[npc.target]).velocity.X) < 16f)
															{
																shootDir = Vector2.Normalize(((Entity)Main.player[npc.target]).Bottom - ((Entity)Main.player[npc.target]).velocity - ((Entity)npc).Top);
															}
															((Entity)npc).velocity = shootDir * 24f;
															SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
															SoundEngine.PlaySound(ref SoundID.NPCHit28, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														}
														if (npc.ai[0] != ((((Entity)npc).velocity.Y == 0f) ? 4f : 7f))
														{
															bird.frame = ((((Entity)npc).velocity.Y != 0f) ? 2 : 0);
															if (((Entity)npc).velocity.Y == 0f && npc.ai[2] > 0f)
															{
																npc.ai[2] -= 300f;
																for (int k = -((Entity)npc).width / 2; k <= ((Entity)npc).width / 2; k++)
																{
																	if (Utils.NextBool(Main.rand, 2))
																	{
																		int e3 = Dust.NewDust(((Entity)npc).BottomLeft + Vector2.UnitX * (float)k - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1f);
																		Main.dust[e3].velocity.Y -= 4f;
																		Main.dust[e3].noGravity = true;
																	}
																}
																Collision.HitTiles(((Entity)npc).position, ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height);
																SoundEngine.PlaySound(ref SoundID.DeerclopsRubbleAttack, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
																Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Bottom, Vector2.UnitY, 16f, 8f, 30, 2400f, "Thundercrash"));
																if (Main.netMode != 1)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
																}
															}
														}
														npc.ai[0] = ((((Entity)npc).velocity.Y == 0f) ? 4f : 7f);
														if (npc.ai[0] == 4f)
														{
															if (((Entity)npc).velocity.Y == 0f && Math.Abs(((Entity)npc).velocity.X) > 1f)
															{
																int e4 = Dust.NewDust(((Entity)npc).Bottom - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
																Dust obj4 = Main.dust[e4];
																obj4.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 1f) - ((Entity)npc).velocity / 2f;
																Main.dust[e4].noGravity = true;
															}
															((Entity)npc).velocity.Y += 0.45f;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
															if (npc.ai[2] % 5f == 0f)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Top - Vector2.UnitY * 480f - Utils.NextVector2Circular(Main.rand, 180f, 32f), Vector2.UnitY * 4f, ModContent.ProjectileType<GrandThunderTelegraph>(), LightningDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
														}
														else if (npc.ai[2] < 0f)
														{
															((Entity)npc).velocity.Y += 0.45f;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
														}
														bool platform = ((Entity)npc).Bottom.Y + ((Entity)npc).velocity.Y < ((Entity)Main.player[npc.target]).Top.Y;
														((Entity)npc).velocity = Collision.TileCollision(((Entity)npc).Top - Vector2.UnitX * (16f + (float)((Entity)npc).direction * 12f), ((Entity)npc).velocity, 32, ((Entity)npc).height, platform, platform, 1);
													}
													if ((npc.ai[2] += 1f) > 300f || npc.ai[2] == 0f)
													{
														npc.localAI[1] = npc.localAI[0];
														npc.localAI[0] = npc.ai[3];
														npc.ai[0] = 0f;
														npc.ai[2] = 0f;
														npc.ai[3] = 1f;
														npc.TargetClosest(true);
														npc.netUpdate = true;
													}
												}
											}
											else
											{
												if (npc.ai[2] >= 0f && npc.ai[2] < 120f)
												{
													if (npc.ai[2] == 60f)
													{
														npc.ai[1] += 1f;
													}
													float lerp4 = ((npc.ai[2] > 60f) ? 1f : (npc.ai[2] / 60f));
													if (shootDir.X != 0f)
													{
														targetPos.X -= ((npc.ai[2] > 80f) ? 420f : 320f) * (float)Math.Sign(shootDir.X);
													}
													targetPos.X += ((Entity)Main.player[npc.target]).velocity.X * 32f;
													targetPos.Y -= ((npc.ai[2] > 80f) ? 164f : 64f);
													if (npc.ai[2] < 110f)
													{
														((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp4 * 0.006f);
													}
													((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp4 * 0.06f);
													npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
												}
												else if (npc.ai[2] > 180f && npc.ai[2] < 240f)
												{
													if (npc.ai[1] == 0f)
													{
														npc.ai[1] += 1f;
													}
													npc.ai[0] = 0f;
													float lerp5 = (npc.ai[2] - 180f) / 60f;
													if (shootDir.X != 0f)
													{
														targetPos.X -= 420f * (float)Math.Sign(shootDir.X);
													}
													targetPos.X += ((Entity)Main.player[npc.target]).velocity.X * 32f;
													targetPos.Y -= 164f;
													if (npc.ai[2] < 230f)
													{
														((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp5 * 0.006f);
													}
													((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp5 * 0.06f);
													npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
												}
												else if (npc.ai[2] < 0f)
												{
													if (npc.ai[2] < -60f)
													{
														npc.ai[2] = -60f;
													}
													if (npc.ai[0] != ((((Entity)npc).velocity.Y == 0f) ? 5f : 2f))
													{
														bird.frame = ((((Entity)npc).velocity.Y != 0f) ? 2 : 0);
														if (((Entity)npc).velocity.Y == 0f)
														{
															for (int l = -((Entity)npc).width / 2; l <= ((Entity)npc).width / 2; l++)
															{
																if (Utils.NextBool(Main.rand, 5))
																{
																	int e5 = Dust.NewDust(((Entity)npc).BottomLeft + Vector2.UnitX * (float)l - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1f);
																	Main.dust[e5].velocity.Y -= 1f;
																	Main.dust[e5].noGravity = true;
																}
															}
															Collision.HitTiles(((Entity)npc).position, ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height);
															SoundEngine.PlaySound(ref SoundID.DeerclopsStep, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														}
													}
													npc.ai[0] = ((((Entity)npc).velocity.Y == 0f) ? 5f : 2f);
													if (npc.ai[2] == -60f)
													{
														((Entity)npc).velocity = shootDir * -8f - Vector2.UnitY;
													}
													else if (npc.justHit)
													{
														if (insideBlocks && shootDir.Y > 0f)
														{
															shootDir.Y *= -1f;
														}
														((Entity)npc).velocity = ((Entity)npc).velocity - (shootDir - Vector2.UnitY);
													}
													if (!insideBlocks)
													{
														((Entity)npc).velocity.Y += ((((Entity)npc).velocity.Y > -0.1f) ? 0.45f : 0.1f);
														((Entity)npc).velocity = ((Entity)npc).velocity * ((((Entity)npc).velocity.Y == 0f) ? 0.92f : 0.95f);
														if (((Entity)npc).velocity.Y == 0f && Math.Abs(((Entity)npc).velocity.X) > 1f)
														{
															int e6 = Dust.NewDust(((Entity)npc).Bottom - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
															Dust obj5 = Main.dust[e6];
															obj5.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 1f) + ((Entity)npc).velocity;
															Main.dust[e6].noGravity = true;
														}
													}
													((Entity)npc).velocity = Collision.TileCollision(((Entity)npc).Top - Vector2.UnitX * (16f + (float)((Entity)npc).direction * 12f), ((Entity)npc).velocity, 32, ((Entity)npc).height, false, false, 1);
												}
												else
												{
													if (npc.ai[2] % 120f == 0f)
													{
														((Entity)npc).velocity.X = (float)Math.Sign(shootDir.X) * 16f;
														dD2_BetsyWindAttack = SoundID.DD2_BetsyWindAttack;
														((SoundStyle)(ref dD2_BetsyWindAttack)).Pitch = 0.5f;
														SoundEngine.PlaySound(ref dD2_BetsyWindAttack, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
													}
													float time3 = npc.ai[2] % 120f;
													((Entity)npc).velocity.Y = (float)Math.Cos((float)Math.PI * (time3 - 120f) / 60f) * 8f;
													for (int m = 0; m < 160; m++)
													{
														if (Collision.SolidCollision(((Entity)npc).Top + new Vector2(-8f, (float)m), 16, 1))
														{
															int e7 = Dust.NewDust(((Entity)npc).Top + Vector2.UnitY * (float)m - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
															Dust obj6 = Main.dust[e7];
															obj6.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 4f) + ((Entity)npc).velocity;
															Main.dust[e7].noGravity = true;
															break;
														}
													}
													npc.ai[0] = ((time3 > 115f) ? 6f : ((npc.ai[2] < 240f) ? 9f : 3f));
													if (time3 > 100f)
													{
														((Entity)npc).velocity.X *= 0.92f;
													}
													else if (npc.ai[2] % 2f == 0f && Main.netMode != 1)
													{
														int spriteHeight3 = -10;
														switch (bird.frame)
														{
														case 0:
															spriteHeight3 -= 2;
															break;
														case 1:
															spriteHeight3 -= 6;
															break;
														case 2:
															spriteHeight3 -= 8;
															break;
														case 3:
															spriteHeight3 -= 10;
															break;
														case 4:
															spriteHeight3 -= 8;
															break;
														case 5:
															spriteHeight3 -= 4;
															break;
														}
														Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(18 * npc.spriteDirection), (float)spriteHeight3), (double)npc.rotation, default(Vector2)) * npc.scale, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
													}
													if (time3 > 110f)
													{
														npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.16f);
													}
												}
												if ((npc.ai[2] += 1f) > 300f || npc.ai[2] == 0f)
												{
													npc.localAI[1] = npc.localAI[0];
													npc.localAI[0] = npc.ai[3];
													npc.ai[0] = 0f;
													npc.ai[2] = 0f;
													npc.ai[3] = 1f;
													npc.TargetClosest(true);
													npc.netUpdate = true;
												}
											}
										}
										else
										{
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
											if (npc.ai[2] == 60f)
											{
												((Entity)npc).velocity = Vector2.Zero;
												if (Main.netMode != 1)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, -new Vector2((float)Math.Sign(shootDir.X) * float.Epsilon, 0.05f), ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, npc.rotation, 0f, 0f);
												}
												npc.ai[0] = 1f;
											}
											else if (npc.ai[2] == 120f)
											{
												npc.ai[0] = 0f;
											}
											else if (npc.ai[2] < 120f && npc.ai[2] % 10f == 0f && Main.netMode != 1)
											{
												int spriteHeight4 = -10;
												switch (bird.frame)
												{
												case 0:
													spriteHeight4 -= 2;
													break;
												case 1:
													spriteHeight4 -= 6;
													break;
												case 2:
													spriteHeight4 -= 8;
													break;
												case 3:
													spriteHeight4 -= 10;
													break;
												case 4:
													spriteHeight4 -= 8;
													break;
												case 5:
													spriteHeight4 -= 4;
													break;
												}
												if (npc.ai[0] == 1f)
												{
													spriteHeight4 -= 8;
												}
												if (npc.ai[2] < 60f)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Top - Vector2.UnitY * 480f - Utils.NextVector2Circular(Main.rand, 180f, 32f), Vector2.UnitY * 4f, ModContent.ProjectileType<GrandThunderTelegraph>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
												}
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)npc.spriteDirection * ((npc.ai[0] == 1f) ? 14f : 18f), (float)spriteHeight4), (double)npc.rotation, default(Vector2)) * npc.scale, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
											}
											if ((npc.ai[2] += 1f) > 180f)
											{
												npc.localAI[1] = npc.localAI[0];
												npc.localAI[0] = npc.ai[3];
												npc.ai[0] = 0f;
												npc.ai[2] = 0f;
												npc.ai[3] = 1f;
												npc.TargetClosest(true);
												npc.netUpdate = true;
											}
										}
									}
									else
									{
										if (npc.ai[2] == 0f)
										{
											((Entity)npc).velocity.Y += 1f;
										}
										else if (npc.ai[2] < 60f)
										{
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
										}
										else if (npc.ai[2] == 60f)
										{
											((Entity)npc).velocity = Vector2.Zero;
											if (Main.netMode != 1)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 10f * npc.scale, -new Vector2((float)Math.Sign(shootDir.X) * float.Epsilon, 0.05f), ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, npc.rotation, 0f, 0f);
											}
											npc.ai[0] = 1f;
										}
										else if (npc.ai[2] == 120f)
										{
											npc.ai[0] = 0f;
										}
										if (Main.netMode != 1 && (npc.ai[2] == 80f || npc.ai[2] == 100f))
										{
											bool summon = true;
											Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
											while (enumerator.MoveNext())
											{
												NPC kids = enumerator.Current;
												if ((float)((Entity)npc).whoAmI == kids.ai[1] - 1f && ((npc.ai[2] == 80f) ? (Math.Abs(kids.ai[3]) == 1f) : (Math.Abs(kids.ai[3]) == 2f)) && kids.ModNPC is StormHatchling)
												{
													kids.ai[2] = -60f;
													kids.netUpdate = true;
													((Entity)kids).velocity = Vector2.Normalize(targetPos - ((Entity)kids).Center) * 12f;
													summon = false;
												}
											}
											if (summon)
											{
												for (int n = -1; n <= 1; n += 2)
												{
													int s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X - 960 * n, (int)targetPos.Y - 540, ModContent.NPCType<StormHatchling>(), 0, 1f, (float)(((Entity)npc).whoAmI + 1), -60f, (float)(n * ((npc.ai[2] != 100f) ? 1 : 2)), 255);
													((Entity)Main.npc[s]).velocity = new Vector2(16f * (float)n, 8f);
													if (s < Main.maxNPCs)
													{
														NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
													}
												}
											}
										}
										if ((npc.ai[2] += 1f) > 180f)
										{
											npc.localAI[1] = npc.localAI[0];
											npc.localAI[0] = npc.ai[3];
											npc.ai[0] = 0f;
											npc.ai[2] = 0f;
											npc.ai[3] = 1f;
											npc.TargetClosest(true);
											npc.netUpdate = true;
										}
									}
								}
								else if (bossRush)
								{
									if (npc.ai[2] == 0f)
									{
										npc.ai[1] += 1f;
										if (shootDir.X != 0f)
										{
											targetPos.X -= 320f * (float)Math.Sign(shootDir.X);
										}
										targetPos.Y -= 160f;
										((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.01f;
									}
									else if (npc.ai[2] > 60f)
									{
										if ((npc.ai[2] - 10f) % 30f == 0f)
										{
											int feathers = ((!legendaryMode) ? 1 : 2);
											if (Main.netMode != 1)
											{
												for (int num6 = -feathers; num6 <= feathers; num6++)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(shootDir, (double)((float)num6 * ((float)Math.PI / 4f) * 0.15f + (float)Main.rand.Next(-99, 100) * 0.001f), default(Vector2)) * (float)Main.rand.Next(80, 120) * 0.1f, ModContent.ProjectileType<ZephyrFeather>(), 11, 0f, Main.myPlayer, 0f, 0f, 0f);
												}
											}
											npc.ai[0] = 1f;
											SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
											if (masterMode && (double)npc.life < (double)npc.lifeMax * 0.5)
											{
												((Entity)npc).velocity = Utils.RotatedBy(shootDir, (double)((float)Math.PI / 2f * (float)(((npc.ai[2] - 10f) % 60f == 0f) ? 1 : (-1))), default(Vector2)) * 16f;
											}
											else
											{
												((Entity)npc).velocity = -shootDir * 8f;
											}
										}
										else if ((npc.ai[2] - 15f) % 30f == 0f)
										{
											npc.ai[0] = 0f;
										}
									}
									if ((npc.ai[2] += 1f) > 180f)
									{
										npc.localAI[1] = npc.localAI[0];
										npc.localAI[0] = npc.ai[3];
										npc.ai[0] = 0f;
										npc.ai[2] = 0f;
										npc.ai[3] = 1f;
										npc.TargetClosest(true);
										npc.netUpdate = true;
									}
									if (((Entity)npc).velocity != Vector2.Zero)
									{
										if (((Vector2)(ref ((Entity)npc).velocity)).Length() < 1f)
										{
											((Entity)npc).velocity = Vector2.Zero;
										}
										else
										{
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
										}
									}
								}
								else
								{
									try
									{
										if (npc.ai[2] == 0f)
										{
											((Entity)npc).velocity.Y += 0.45f;
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
											for (int num7 = 0; num7 < 160; num7++)
											{
												int j2 = Main.rand.Next(((Entity)npc).width + 1);
												if (Collision.SolidCollision(((Entity)npc).position + new Vector2(-8f + (float)j2, (float)num7), 16, 1))
												{
													int e8 = Dust.NewDust(((Entity)npc).position + new Vector2((float)j2 - 1f, (float)num7 - 1f), 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f - (float)num7 / 160f);
													Main.dust[e8].velocity.X = (((Entity)npc).Center.X - Main.dust[e8].position.X) * 0.01f;
													Main.dust[e8].velocity.Y -= 8f - Math.Abs(Main.dust[e8].velocity.X) * 0.01f;
													Main.dust[e8].noGravity = true;
													break;
												}
											}
											bool platform2 = ((Entity)npc).Bottom.Y + ((Entity)npc).velocity.Y < ((Entity)Main.player[npc.target]).Top.Y;
											((Entity)npc).velocity = Collision.TileCollision(((Entity)npc).Top - Vector2.UnitX * (16f + (float)((Entity)npc).direction * 12f), ((Entity)npc).velocity, 32, ((Entity)npc).height, platform2, platform2, 1);
											if (((Entity)npc).velocity.Y == 0f && ((Entity)npc).oldVelocity.Y == 0f)
											{
												npc.ai[0] = 4f;
												switch (npc.frame.Y / npc.frame.Height)
												{
												case 5:
													bird.frame = 1;
													break;
												case 1:
													bird.frame = 2;
													break;
												default:
													if (bird.frame > 0)
													{
														bird.frame = 4;
													}
													break;
												}
												npc.ai[2] += 1f;
												npc.netUpdate = true;
											}
										}
										else
										{
											if (npc.ai[0] == 4f && bird.frame >= 3 && bird.frame <= 4)
											{
												npc.ai[0] = 8f;
												npc.netUpdate = true;
											}
											if (npc.ai[2] > 20f)
											{
												npc.spriteDirection = (((Entity)npc).direction = Math.Sign(shootDir.X));
											}
											if (npc.ai[2] % 30f == 0f)
											{
												int feathers2 = ((!legendaryMode) ? 1 : 2);
												if (Main.netMode != 1)
												{
													for (int num8 = -feathers2; num8 <= feathers2; num8++)
													{
														Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(shootDir, (double)((float)num8 * ((float)Math.PI / 4f) * 0.15f + (float)Main.rand.Next(-99, 100) * 0.001f), default(Vector2)) * (float)Main.rand.Next(80, 120) * 0.1f, ModContent.ProjectileType<ZephyrFeather>(), 11, 0f, Main.myPlayer, 0f, 0f, 0f);
													}
												}
												bird.frame = 4;
												SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
											}
											if (npc.ai[2] >= 30f)
											{
												float num9 = npc.ai[2] % 30f;
												if (num9 != 0f && num9 != 1f && num9 != 2f && num9 != 3f && num9 != 4f)
												{
													if (num9 != 5f && num9 != 6f && num9 != 7f && num9 != 8f)
													{
														if (num9 != 9f && num9 != 10f && num9 != 11f && num9 != 12f)
														{
															if (num9 != 13f && num9 != 14f && num9 != 15f)
															{
																if (num9 != 16f && num9 != 17f && num9 != 18f)
																{
																	if (num9 == 19f || num9 == 20f)
																	{
																		bird.frame = 3;
																	}
																}
																else
																{
																	bird.frame = 2;
																}
															}
															else
															{
																bird.frame = 1;
															}
														}
														else
														{
															bird.frame = 0;
														}
													}
													else
													{
														bird.frame = 5;
													}
												}
												else
												{
													bird.frame = 4;
												}
											}
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
											npc.ai[2] += 1f;
										}
									}
									catch
									{
										((Entity)npc).velocity = ((Entity)npc).oldVelocity;
										((Entity)npc).position = ((Entity)npc).oldPosition;
										npc.ai[2] += 1f;
									}
									if (npc.ai[2] >= 180f)
									{
										npc.localAI[1] = npc.localAI[0];
										npc.localAI[0] = npc.ai[3];
										npc.ai[0] = 0f;
										npc.ai[2] = 0f;
										npc.ai[3] = 1f;
										npc.TargetClosest(true);
										npc.netUpdate = true;
									}
								}
							}
							else
							{
								if (npc.ai[2] >= 0f && npc.ai[2] < 120f)
								{
									if (npc.ai[2] == 60f)
									{
										npc.ai[1] += 1f;
									}
									float lerp6 = ((npc.ai[2] > 60f) ? 1f : (npc.ai[2] / 60f));
									if (shootDir.X != 0f)
									{
										targetPos.X -= 64f * (float)Math.Sign(shootDir.X) * lerp6;
									}
									targetPos.Y -= ((npc.ai[2] > 80f) ? 300f : 240f);
									if (npc.ai[2] == 100f)
									{
										((Entity)npc).velocity.Y -= 1f;
									}
									if (npc.ai[2] < 100f)
									{
										((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp6 * 0.006f);
									}
									((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp6 * 0.06f);
									npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
								}
								else
								{
									if (npc.ai[2] == 120f)
									{
										if (Math.Abs(((Entity)Main.player[npc.target]).velocity.X) < 16f)
										{
											shootDir = Vector2.Normalize(((Entity)Main.player[npc.target]).Bottom - ((Entity)Main.player[npc.target]).velocity - ((Entity)npc).Top);
										}
										((Entity)npc).velocity = shootDir * 24f;
										SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										SoundEngine.PlaySound(ref SoundID.NPCHit28, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
									}
									if (npc.ai[0] != ((((Entity)npc).velocity.Y == 0f) ? 4f : 7f))
									{
										bird.frame = ((((Entity)npc).velocity.Y != 0f) ? 2 : 0);
										if (((Entity)npc).velocity.Y == 0f && npc.ai[2] > 0f)
										{
											npc.ai[2] -= 180f;
											for (int num10 = -((Entity)npc).width / 2; num10 <= ((Entity)npc).width / 2; num10++)
											{
												if (Utils.NextBool(Main.rand, 2))
												{
													int e9 = Dust.NewDust(((Entity)npc).BottomLeft + Vector2.UnitX * (float)num10 - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1f);
													Main.dust[e9].velocity.Y -= 4f;
													Main.dust[e9].noGravity = true;
												}
											}
											Collision.HitTiles(((Entity)npc).position, ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height);
											SoundEngine.PlaySound(ref SoundID.DeerclopsRubbleAttack, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
											Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Bottom, Vector2.UnitY, 16f, 8f, 30, 600f, "Thundercrash"));
											if (Main.netMode != 1)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
											}
										}
									}
									npc.ai[0] = ((((Entity)npc).velocity.Y == 0f) ? 4f : 7f);
									if (npc.ai[0] == 4f)
									{
										if (((Entity)npc).velocity.Y == 0f && Math.Abs(((Entity)npc).velocity.X) > 1f)
										{
											int e10 = Dust.NewDust(((Entity)npc).Bottom - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
											Dust obj8 = Main.dust[e10];
											obj8.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 1f) - ((Entity)npc).velocity / 2f;
											Main.dust[e10].noGravity = true;
										}
										((Entity)npc).velocity.Y += 0.45f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
									}
									else if (npc.ai[2] < 0f)
									{
										((Entity)npc).velocity.Y += 0.45f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
									}
									bool platform3 = ((Entity)npc).Bottom.Y + ((Entity)npc).velocity.Y < ((Entity)Main.player[npc.target]).Top.Y;
									((Entity)npc).velocity = Collision.TileCollision(((Entity)npc).Top - Vector2.UnitX * (16f + (float)((Entity)npc).direction * 12f), ((Entity)npc).velocity, 32, ((Entity)npc).height, platform3, platform3, 1);
								}
								if ((npc.ai[2] += 1f) > 180f || npc.ai[2] == 0f)
								{
									npc.localAI[1] = npc.localAI[0];
									npc.localAI[0] = npc.ai[3];
									npc.ai[0] = 0f;
									npc.ai[2] = 0f;
									npc.ai[3] = 1f;
									bird.frame++;
									npc.TargetClosest(true);
									npc.netUpdate = true;
								}
							}
						}
						else
						{
							if (npc.ai[2] >= 0f && npc.ai[2] < 120f)
							{
								if (npc.ai[2] == 60f)
								{
									npc.ai[1] += 1f;
								}
								float lerp7 = ((npc.ai[2] > 60f) ? 1f : (npc.ai[2] / 60f));
								if (shootDir.X != 0f)
								{
									targetPos.X -= ((npc.ai[2] > 80f) ? 420f : 320f) * (float)Math.Sign(shootDir.X);
								}
								targetPos.X += ((Entity)Main.player[npc.target]).velocity.X * 32f;
								targetPos.Y -= ((npc.ai[2] > 80f) ? 164f : 64f);
								if (npc.ai[2] < 110f)
								{
									((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * (0.004f + lerp7 * 0.006f);
								}
								((Entity)npc).velocity = ((Entity)npc).velocity * (0.96f - lerp7 * 0.06f);
								npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
							}
							else if (npc.ai[2] < 0f)
							{
								if (npc.ai[0] != ((((Entity)npc).velocity.Y == 0f) ? 5f : 2f))
								{
									bird.frame = ((((Entity)npc).velocity.Y != 0f) ? 2 : 0);
									if (((Entity)npc).velocity.Y == 0f)
									{
										for (int num11 = -((Entity)npc).width / 2; num11 <= ((Entity)npc).width / 2; num11++)
										{
											if (Utils.NextBool(Main.rand, 5))
											{
												int e11 = Dust.NewDust(((Entity)npc).BottomLeft + Vector2.UnitX * (float)num11 - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1f);
												Main.dust[e11].velocity.Y -= 1f;
												Main.dust[e11].noGravity = true;
											}
										}
										Collision.HitTiles(((Entity)npc).position, ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height);
										SoundEngine.PlaySound(ref SoundID.DeerclopsStep, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
									}
								}
								npc.ai[0] = ((((Entity)npc).velocity.Y == 0f) ? 5f : 2f);
								if (npc.ai[2] == -180f)
								{
									((Entity)npc).velocity = shootDir * -8f - Vector2.UnitY;
								}
								else if (npc.justHit)
								{
									if (insideBlocks && shootDir.Y > 0f)
									{
										shootDir.Y *= -1f;
									}
									((Entity)npc).velocity = ((Entity)npc).velocity - (shootDir - Vector2.UnitY);
								}
								if (!insideBlocks)
								{
									((Entity)npc).velocity.Y += ((((Entity)npc).velocity.Y > -0.1f) ? 0.45f : 0.1f);
									((Entity)npc).velocity = ((Entity)npc).velocity * ((((Entity)npc).velocity.Y == 0f) ? 0.92f : 0.95f);
									if (((Entity)npc).velocity.Y == 0f && Math.Abs(((Entity)npc).velocity.X) > 1f)
									{
										int e12 = Dust.NewDust(((Entity)npc).Bottom - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
										Dust obj9 = Main.dust[e12];
										obj9.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 1f) + ((Entity)npc).velocity;
										Main.dust[e12].noGravity = true;
									}
								}
								((Entity)npc).velocity = Collision.TileCollision(((Entity)npc).Top - Vector2.UnitX * (16f + (float)((Entity)npc).direction * 12f), ((Entity)npc).velocity, 32, ((Entity)npc).height, false, false, 1);
							}
							else
							{
								if (npc.ai[2] == 120f)
								{
									((Entity)npc).velocity.X = (float)Math.Sign(shootDir.X) * 16f;
									dD2_BetsyWindAttack = SoundID.DD2_BetsyWindAttack;
									((SoundStyle)(ref dD2_BetsyWindAttack)).Pitch = 0.5f;
									SoundEngine.PlaySound(ref dD2_BetsyWindAttack, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
								}
								((Entity)npc).velocity.Y = (float)Math.Cos((float)Math.PI * (npc.ai[2] - 120f) / 60f) * 8f;
								for (int num12 = 0; num12 < 160; num12++)
								{
									if (Collision.SolidCollision(((Entity)npc).Top + new Vector2(-8f, (float)num12), 16, 1))
									{
										int e13 = Dust.NewDust(((Entity)npc).Top + Vector2.UnitY * (float)num12 - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
										Dust obj10 = Main.dust[e13];
										obj10.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 4f) + ((Entity)npc).velocity;
										Main.dust[e13].noGravity = true;
										break;
									}
								}
								npc.ai[0] = ((npc.ai[2] > 175f) ? 6f : 3f);
								if (npc.ai[2] > 160f)
								{
									((Entity)npc).velocity.X *= 0.92f;
								}
								if (npc.ai[2] > 170f)
								{
									npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.16f);
								}
							}
							if ((npc.ai[2] += 1f) > 180f || npc.ai[2] == 0f)
							{
								npc.localAI[1] = npc.localAI[0];
								npc.localAI[0] = npc.ai[3];
								npc.ai[0] = 0f;
								npc.ai[2] = 0f;
								npc.ai[3] = 1f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
						}
					}
					else
					{
						if ((npc.ai[2] += 1f) > (legendaryMode ? 20f : (masterMode ? 120f : 180f)))
						{
							List<int> randomAtk = ((npc.localAI[0] > 5f) ? new List<int> { 7, 8, 9 } : new List<int> { 2, 3, 4, 5 });
							if (randomAtk.Contains((int)npc.localAI[0]))
							{
								randomAtk.Remove((int)npc.localAI[0]);
							}
							if (randomAtk.Contains((int)npc.localAI[1]))
							{
								randomAtk.Remove((int)npc.localAI[1]);
							}
							npc.ai[2] = 0f;
							npc.ai[3] = Utils.Next<int>(Main.rand, randomAtk.ToArray());
							npc.TargetClosest(true);
							npc.netUpdate = true;
						}
						targetPos.Y -= 240f;
						((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.004f * ((legendaryMode || npc.ai[2] > 60f) ? 1f : (npc.ai[2] / 60f));
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.96f;
						if (!legendaryMode && (npc.localAI[0] == 2f || npc.localAI[0] == 4f || npc.localAI[0] == 7f) && npc.ai[2] < 60f)
						{
							((Entity)npc).velocity.X *= npc.ai[2] / 60f;
						}
						if ((npc.localAI[0] == 7f || (npc.localAI[0] >= 2f && npc.localAI[0] <= 4f)) && npc.ai[2] < 60f)
						{
							npc.frameCounter += ((npc.ai[2] < 30f) ? 1.0 : 0.5);
						}
						for (int num13 = 0; num13 < 160; num13++)
						{
							int j3 = Main.rand.Next(((Entity)npc).width + 1);
							if (Collision.SolidCollision(((Entity)npc).position + new Vector2(-8f + (float)j3, (float)num13), 16, 1))
							{
								int e14 = Dust.NewDust(((Entity)npc).position + new Vector2((float)j3 - 1f, (float)num13 - 1f), 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f - (float)num13 / 160f);
								Main.dust[e14].velocity.X = (((Entity)npc).Center.X - Main.dust[e14].position.X) * 0.01f;
								Main.dust[e14].velocity.Y -= 8f - Math.Abs(Main.dust[e14].velocity.X) * 0.01f;
								Main.dust[e14].noGravity = true;
								break;
							}
						}
						npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f);
					}
				}
				else
				{
					if (npc.ai[2] == 0f)
					{
						((Entity)npc).Center = targetPos - Vector2.UnitY * 600f;
						npc.alpha = 255;
					}
					else if (npc.ai[2] >= 90f)
					{
						((Entity)npc).velocity = Vector2.Zero;
						if (npc.ai[2] == 90f && Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 10f * npc.scale, -new Vector2((float)Math.Sign(shootDir.X) * float.Epsilon, 0.05f), ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, npc.rotation, 0f, 0f);
						}
						npc.ai[0] = 1f;
					}
					else
					{
						if (npc.alpha > 0)
						{
							npc.alpha -= 15;
						}
						((Entity)npc).velocity.Y = MathHelper.Lerp(8f, 0f, npc.ai[2] / 120f) / despawnDistanceMultiplier;
					}
					if ((npc.ai[2] += 1f) > 120f)
					{
						npc.alpha = 0;
						((Entity)npc).velocity.Y = 0f;
						npc.ai[0] = 0f;
						npc.ai[2] = 0f;
						npc.ai[3] += 1f;
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
				}
			}
			npc.dontTakeDamage = npc.ai[3] == 0f || npc.ai[3] == 6f;
			if (npc.ai[1] > 0f && (npc.ai[1] += 1f) > 60f)
			{
				npc.ai[1] = 0f;
			}
			if (shootDir.X != 0f && npc.ai[0] == 0f)
			{
				npc.spriteDirection = Math.Sign(shootDir.X);
			}
			npc.rotation = ((npc.ai[0] == 4f || npc.ai[0] == 6f) ? (npc.rotation * 0.94f) : ((npc.ai[0] == 3f || npc.ai[0] == 9f) ? (Utils.ToRotation(((Entity)npc).velocity) - (float)(npc.spriteDirection - 1) * ((float)Math.PI / 2f)) : (((Entity)npc).velocity.X / 60f)));
		}
		else if (npc.ModNPC is StormHatchling)
		{
			if ((npc.ai[2] += 1f) > 0f)
			{
				if (npc.ai[2] < 40f)
				{
					if (npc.ai[0] == 1f)
					{
						npc.ai[0] = 2f;
						npc.netUpdate = true;
					}
					((Entity)npc).velocity.Y -= 1f - npc.ai[2] / 40f;
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.94f;
					npc.frameCounter += 0.4;
					((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X);
				}
				else if (npc.ai[1] > 0f)
				{
					NPC mother = Main.npc[(int)npc.ai[1] - 1];
					npc.target = mother.target;
					Vector2 targetPos2 = ((npc.ai[2] < 100f && mother.ai[3] != 2f) ? (((Entity)Main.player[npc.target]).Top - Vector2.UnitY * 160f) : (((Entity)mother).Top + ((Entity)mother).velocity * despawnDistanceMultiplier));
					((Entity)npc).direction = Math.Sign(((Entity)Main.player[npc.target]).Center.X - ((Entity)npc).Center.X);
					targetPos2.X -= npc.ai[3] * 64f;
					if (mother.ai[3] != 4f && targetPos2.Y > ((Entity)Main.player[npc.target]).position.Y - 240f)
					{
						targetPos2.Y = ((Entity)Main.player[npc.target]).position.Y - 240f;
					}
					if (mother.ai[3] == 2f && mother.ai[2] == 5f * Math.Abs(npc.ai[3]) && Main.expertMode)
					{
						npc.ai[2] = -20f;
						((Entity)npc).velocity = Vector2.Normalize(new Vector2(((Entity)mother).Center.X, ((Entity)Main.player[npc.target]).Bottom.Y) - ((Entity)npc).Center) * 20f;
					}
					if (Main.netMode != 1 && npc.ai[0] == 2f && ((Utils.NextBool(Main.rand, 5) && Math.Abs(((Entity)Main.player[npc.target]).Center.X - ((Entity)npc).Center.X) < 80f) || npc.ai[2] >= ((mother.ai[3] == 2f) ? 240f : 100f)))
					{
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom, Vector2.UnitY * 8f, ModContent.ProjectileType<FallingSand>(), FlareDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
						npc.ai[0] = 0f;
						npc.netUpdate = true;
					}
					if (Math.Abs(npc.ai[3]) == 1f)
					{
						targetPos2.Y -= 64f;
					}
					if (((Entity)npc).Distance(targetPos2 + ((Entity)npc).velocity) < 160f && npc.ai[2] > 100f)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity + ((Entity)mother).velocity * 0.1f * despawnDistanceMultiplier;
					}
					((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos2 - ((Entity)npc).Center) * 0.01f * ((npc.ai[2] > 100f) ? 1f : ((npc.ai[2] - 40f) / 60f));
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
					if (!((Entity)mother).active || mother.ai[3] > 5f)
					{
						npc.ai[0] = 0f;
						npc.ai[1] = 0f;
						npc.ai[2] = 0f;
						npc.ai[3] = 0f;
						((Entity)npc).velocity = Vector2.Zero;
						npc.netUpdate = true;
					}
				}
				else if (npc.ai[2] > 100f)
				{
					((Entity)npc).active = false;
					npc.netUpdate = true;
				}
				npc.frameCounter += (double)(((Vector2)(ref ((Entity)npc).velocity)).Length() * 0.04f + 0.1f);
			}
			else
			{
				if (((Entity)npc).velocity.Y == 0f)
				{
					Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Bottom, Vector2.UnitY, 16f, 8f, 30, 80f, "Hatchling landed"));
					if (Math.Abs(((Entity)npc).velocity.X) > 1f)
					{
						int e15 = Dust.NewDust(((Entity)npc).Bottom - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1f);
						Dust obj11 = Main.dust[e15];
						obj11.velocity -= new Vector2((float)Math.Sign(((Entity)npc).velocity.X), 1f) - ((Entity)npc).velocity / 2f;
						Main.dust[e15].noGravity = true;
					}
					((Entity)npc).velocity.X *= 0.92f;
					if (npc.ai[0] == 0f)
					{
						npc.ai[0] = 1f;
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * (float)((Entity)npc).height / 2f, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<GrandThunderBirdEffects>(), 0, 0f, Main.myPlayer, (float)(Main.rand.Next(3) + 1), 0f, 0f);
						}
					}
					npc.netUpdate = true;
				}
				((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X);
			}
			if (npc.ai[2] < -40f || npc.noTileCollide)
			{
				npc.noTileCollide = Collision.SolidCollision(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height);
			}
		}
		return false;
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if (npc.ModNPC is StormHatchling)
		{
			if (npc.ai[2] < 0f)
			{
				npc.frame.Y = frameHeight * ((((Entity)npc).velocity.Y != 0f) ? 4 : ((Math.Abs(((Entity)npc).velocity.X) < 2f) ? 3 : 5));
				npc.frameCounter = (double)Main.rand.Next(10) * 0.1;
			}
			else if (npc.frame.Y < frameHeight * 2)
			{
				npc.frame.Y = frameHeight * 2;
				npc.frameCounter += 4.0;
			}
			npc.rotation = ((Entity)npc).velocity.X / 30f;
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		TheGrandThunderBird bird = (TheGrandThunderBird)(object)((modNPC is TheGrandThunderBird) ? modNPC : null);
		if (bird == null)
		{
			return;
		}
		if (npc.ai[0] == 2f)
		{
			if (((Entity)npc).velocity.Y < 0f)
			{
				npc.frameCounter += 1.0;
			}
			if (npc.frameCounter >= 9.0)
			{
				npc.frameCounter = 0.0;
			}
			bird.frame = (int)(npc.frameCounter / 3.0);
			npc.frame.Y = bird.frame * frameHeight;
			if (bird.frame < 2)
			{
				npc.frameCounter += 1.0;
			}
		}
		else if (npc.ai[0] == 3f || npc.ai[0] == 9f)
		{
			bird.frame = ((((Entity)npc).velocity.Y < 0f) ? 1 : 0);
			npc.frame.Y = bird.frame * frameHeight;
			npc.frameCounter = 0.0;
		}
		else if (npc.ai[0] == 4f)
		{
			bird.frame = (int)(npc.frameCounter / 2.0);
			if (bird.frame >= 2 && Math.Abs(((Entity)npc).velocity.X) < 2f)
			{
				bird.frame++;
			}
			npc.frame.Y = bird.frame * frameHeight;
			if (bird.frame >= 2)
			{
				npc.frameCounter -= 1.0;
			}
		}
		else if (npc.ai[0] == 5f)
		{
			if (bird.frame == 0 && npc.frameCounter == 0.0)
			{
				bird.frame = 3;
			}
			npc.frame.Y = bird.frame * frameHeight;
		}
		else if (npc.ai[0] == 7f)
		{
			bird.frame = (int)(npc.frameCounter / 2.0);
			npc.frame.Y = bird.frame * frameHeight;
			if (bird.frame >= 2)
			{
				npc.frameCounter -= 1.0;
			}
		}
		else if (npc.ai[0] == 8f)
		{
			npc.frame.Y = bird.frame * frameHeight;
			npc.frameCounter = 0.0;
		}
		else if (npc.ai[0] > 0f && npc.ai[0] != 1f && npc.ai[0] != 6f)
		{
			npc.frameCounter = 0.0;
		}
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

	public override bool PreDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).PreDraw(npc, sprite, screenPosition, lightColor);
		}
		lightColor = npc.GetNPCColorTintedByBuffs(npc.GetAlpha(lightColor));
		Vector2 center = ((Entity)npc).Center - screenPosition;
		SpriteEffects spriteEffects = (SpriteEffects)(npc.spriteDirection > 0);
		ModNPC modNPC = npc.ModNPC;
		TheGrandThunderBird bird = (TheGrandThunderBird)(object)((modNPC is TheGrandThunderBird) ? modNPC : null);
		if (bird != null)
		{
			string path = "ThoriumRework/NPCs/GrandThunderBird_Idle";
			int frameCount = 6;
			float num = npc.ai[0];
			if (num != 1f)
			{
				if (num != 2f)
				{
					if (num != 3f && num != 9f)
					{
						if (num != 4f && num != 8f)
						{
							if (num != 5f)
							{
								if (num == 7f)
								{
									path = "ThoriumRework/NPCs/GrandThunderBird_Swoop";
									frameCount = 3;
								}
							}
							else
							{
								path = "ThoriumRework/NPCs/GrandThunderBird_GroundedAndStunned";
							}
						}
						else
						{
							path = "ThoriumRework/NPCs/GrandThunderBird_Grounded";
						}
					}
					else
					{
						path = "ThoriumRework/NPCs/GrandThunderBird_Dash";
						frameCount = 2;
					}
				}
				else
				{
					path = "ThoriumRework/NPCs/GrandThunderBird_Stun";
					frameCount = 3;
				}
			}
			else
			{
				path = ((ModNPC)bird).Texture;
				frameCount = Main.npcFrameCount[npc.type];
			}
			npc.frame.Y %= npc.frame.Height * frameCount;
			Texture2D texture = ModContent.Request<Texture2D>(path, (AssetRequestMode)2).Value;
			bool drawAfterImages = npc.ai[2] > 120f && (npc.ai[3] == 2f || npc.ai[3] == 7f || npc.ai[3] == 8f || npc.ai[3] == 9f || npc.ai[0] == 7f);
			if (npc.ai[3] >= 7f && npc.ai[3] <= 9f && npc.ai[2] > 180f && npc.ai[2] < 240f)
			{
				drawAfterImages = false;
			}
			Color cyan;
			if (drawAfterImages)
			{
				int afterImageStart = 120;
				int afterImageEnd = 180;
				if (npc.ai[3] >= 7f && npc.ai[3] <= 9f && npc.ai[2] > 240f)
				{
					afterImageStart += 120;
					afterImageEnd += 120;
				}
				for (int i = ((!(npc.ai[2] < (float)(afterImageEnd - npc.oldPos.Length))) ? ((int)npc.ai[2] - (afterImageEnd - npc.oldPos.Length)) : 0); i < (int)MathHelper.Min(npc.ai[2] - (float)afterImageStart, (float)npc.oldPos.Length); i++)
				{
					Texture2D obj = texture;
					Vector2 val = center - ((Entity)npc).position + npc.oldPos[i];
					Rectangle? val2 = npc.frame;
					Color val3;
					if (!(npc.localAI[0] > 5f))
					{
						val3 = lightColor;
					}
					else
					{
						cyan = Color.Cyan;
						((Color)(ref cyan)).A = 0;
						val3 = cyan;
					}
					sprite.Draw(obj, val, val2, val3 * ((float)(npc.oldPos.Length - i) / (float)npc.oldPos.Length) * 0.5f, npc.oldRot[i], new Vector2(67f, 73f), npc.scale, spriteEffects, 0f);
				}
			}
			if (npc.ai[3] == 6f || npc.localAI[0] > 5f)
			{
				float lerp = ((npc.ai[3] == 6f && npc.ai[2] < 60f) ? (npc.ai[2] / 60f) : 1f);
				for (int j = 0; j < 4; j++)
				{
					Texture2D obj2 = texture;
					Vector2 val4 = center + Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 2f * (float)j + lerp * (float)npc.spriteDirection * ((float)Math.PI * 2f)), default(Vector2)) * MathHelper.Lerp(16f, 3f, lerp);
					Rectangle? val5 = npc.frame;
					cyan = Color.Cyan;
					((Color)(ref cyan)).A = 0;
					sprite.Draw(obj2, val4, val5, cyan * lerp * 0.5f, npc.rotation, new Vector2(67f, 73f), npc.scale, spriteEffects, 0f);
				}
			}
			sprite.Draw(texture, center, (Rectangle?)npc.frame, lightColor, npc.rotation, new Vector2(67f, 73f), npc.scale, spriteEffects, 0f);
			if (npc.ai[1] <= 0f || frameCount != 6)
			{
				return false;
			}
			texture = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value;
			int spriteHeight = -10;
			switch (bird.frame)
			{
			case 0:
				spriteHeight -= 2;
				break;
			case 1:
				spriteHeight -= 6;
				break;
			case 2:
				spriteHeight -= 8;
				break;
			case 3:
				spriteHeight -= 10;
				break;
			case 4:
				spriteHeight -= 8;
				break;
			case 5:
				spriteHeight -= 4;
				break;
			}
			Color eyeColor = Color.Cyan;
			if (npc.ai[3] == 2f)
			{
				eyeColor = Color.Gold;
			}
			else if (npc.ai[3] == 7f && npc.ai[2] > 180f)
			{
				eyeColor = Color.Gold;
			}
			eyeColor *= (float)Math.Sin((float)Math.PI * npc.ai[1] / 60f);
			((Color)(ref eyeColor)).A = 0;
			sprite.Draw(texture, ((Entity)npc).Center - screenPosition + Utils.RotatedBy(new Vector2((float)(18 * npc.spriteDirection), (float)spriteHeight), (double)npc.rotation, default(Vector2)) * npc.scale, (Rectangle?)null, eyeColor, npc.rotation + (float)Math.PI * npc.ai[1] / 60f * (float)npc.spriteDirection, Utils.Size(texture) / 2f, npc.scale * 0.8f, (SpriteEffects)0, 0f);
		}
		else if (npc.ModNPC is StormHatchling)
		{
			Texture2D texture2 = ModContent.Request<Texture2D>((npc.ai[0] == 2f) ? "Terraria/Images/Projectile_31" : "ThoriumRework/NPCs/StormHatchling", (AssetRequestMode)2).Value;
			float yOffset = -2f;
			int num2 = npc.frame.Y / npc.frame.Height;
			if ((uint)(num2 - 4) <= 1u)
			{
				yOffset = 0f;
			}
			center.Y -= 2f;
			if (npc.ai[0] == 2f)
			{
				sprite.Draw(texture2, center, (Rectangle?)null, lightColor, npc.rotation, Utils.Size(texture2) / 2f - new Vector2(0f, 18f), npc.scale, spriteEffects, 0f);
				texture2 = ModContent.Request<Texture2D>("ThoriumRework/NPCs/StormHatchling_Alt", (AssetRequestMode)2).Value;
			}
			Rectangle frame = default(Rectangle);
			((Rectangle)(ref frame))._002Ector(0, texture2.Height * (npc.frame.Y / npc.frame.Height) / Main.npcFrameCount[npc.type], texture2.Width, texture2.Height / Main.npcFrameCount[npc.type]);
			sprite.Draw(texture2, center, (Rectangle?)frame, lightColor, npc.rotation, new Vector2(51f, 36f + yOffset), npc.scale, spriteEffects, 0f);
		}
		return false;
	}
}
