using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.Projectiles.Boss;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class StarScouterRework : GlobalNPC
{
	public static int VaporizeDamage = 16;

	public static int GravitonDamage = 18;

	public static int SniperDamage = 24;

	public static int BeamDamage = 35;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().scout;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!(npc.ModNPC is StarScouter))
		{
			return npc.ModNPC is ScouterCoreBase;
		}
		return true;
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is StarScouter))
		{
			return;
		}
		VaporizeDamage = 16;
		GravitonDamage = 18;
		SniperDamage = 24;
		BeamDamage = 35;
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
				VaporizeDamage *= 3;
				GravitonDamage *= 3;
				SniperDamage *= 4;
				BeamDamage *= 5;
			}
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_45a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_45b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c96: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_4783: Unknown result type (might be due to invalid IL or missing references)
		//IL_4788: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4862: Unknown result type (might be due to invalid IL or missing references)
		//IL_4867: Unknown result type (might be due to invalid IL or missing references)
		//IL_486a: Unknown result type (might be due to invalid IL or missing references)
		//IL_486f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4879: Unknown result type (might be due to invalid IL or missing references)
		//IL_487e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4883: Unknown result type (might be due to invalid IL or missing references)
		//IL_47b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_47bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_47c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_47cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_47d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_47dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_47e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_47eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4812: Unknown result type (might be due to invalid IL or missing references)
		//IL_4818: Unknown result type (might be due to invalid IL or missing references)
		//IL_481a: Unknown result type (might be due to invalid IL or missing references)
		//IL_482e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4895: Unknown result type (might be due to invalid IL or missing references)
		//IL_48ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_48b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4954: Unknown result type (might be due to invalid IL or missing references)
		//IL_495f: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_48ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_48ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_48fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_4904: Unknown result type (might be due to invalid IL or missing references)
		//IL_4909: Unknown result type (might be due to invalid IL or missing references)
		//IL_490e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4918: Unknown result type (might be due to invalid IL or missing references)
		//IL_4973: Unknown result type (might be due to invalid IL or missing references)
		//IL_4978: Unknown result type (might be due to invalid IL or missing references)
		//IL_49b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_49c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_100f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1011: Unknown result type (might be due to invalid IL or missing references)
		//IL_101b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_43ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_43fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_440b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4411: Unknown result type (might be due to invalid IL or missing references)
		//IL_4413: Unknown result type (might be due to invalid IL or missing references)
		//IL_4418: Unknown result type (might be due to invalid IL or missing references)
		//IL_441d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4422: Unknown result type (might be due to invalid IL or missing references)
		//IL_444c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4452: Unknown result type (might be due to invalid IL or missing references)
		//IL_4469: Unknown result type (might be due to invalid IL or missing references)
		//IL_4478: Unknown result type (might be due to invalid IL or missing references)
		//IL_447e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4483: Unknown result type (might be due to invalid IL or missing references)
		//IL_4488: Unknown result type (might be due to invalid IL or missing references)
		//IL_448d: Unknown result type (might be due to invalid IL or missing references)
		//IL_44a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_44b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_44be: Unknown result type (might be due to invalid IL or missing references)
		//IL_44c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_44c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_44cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_44ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_4505: Unknown result type (might be due to invalid IL or missing references)
		//IL_451c: Unknown result type (might be due to invalid IL or missing references)
		//IL_452b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4531: Unknown result type (might be due to invalid IL or missing references)
		//IL_4536: Unknown result type (might be due to invalid IL or missing references)
		//IL_453b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1049: Unknown result type (might be due to invalid IL or missing references)
		//IL_104e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1054: Unknown result type (might be due to invalid IL or missing references)
		//IL_1059: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1063: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_107f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1084: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_123c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1669: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1601: Unknown result type (might be due to invalid IL or missing references)
		//IL_1606: Unknown result type (might be due to invalid IL or missing references)
		//IL_1632: Unknown result type (might be due to invalid IL or missing references)
		//IL_1637: Unknown result type (might be due to invalid IL or missing references)
		//IL_163c: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1935: Unknown result type (might be due to invalid IL or missing references)
		//IL_193f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1944: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1848: Unknown result type (might be due to invalid IL or missing references)
		//IL_184d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1964: Unknown result type (might be due to invalid IL or missing references)
		//IL_1124: Unknown result type (might be due to invalid IL or missing references)
		//IL_1129: Unknown result type (might be due to invalid IL or missing references)
		//IL_1133: Unknown result type (might be due to invalid IL or missing references)
		//IL_1138: Unknown result type (might be due to invalid IL or missing references)
		//IL_113d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1144: Unknown result type (might be due to invalid IL or missing references)
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_118c: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_198e: Unknown result type (might be due to invalid IL or missing references)
		//IL_199b: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19be: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_1699: Unknown result type (might be due to invalid IL or missing references)
		//IL_169e: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16db: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_127b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_128e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1294: Unknown result type (might be due to invalid IL or missing references)
		//IL_1296: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_25bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_25bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2903: Unknown result type (might be due to invalid IL or missing references)
		//IL_2908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1451: Unknown result type (might be due to invalid IL or missing references)
		//IL_1456: Unknown result type (might be due to invalid IL or missing references)
		//IL_1464: Unknown result type (might be due to invalid IL or missing references)
		//IL_146a: Unknown result type (might be due to invalid IL or missing references)
		//IL_146c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1477: Unknown result type (might be due to invalid IL or missing references)
		//IL_1481: Unknown result type (might be due to invalid IL or missing references)
		//IL_1486: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1726: Unknown result type (might be due to invalid IL or missing references)
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1743: Unknown result type (might be due to invalid IL or missing references)
		//IL_1748: Unknown result type (might be due to invalid IL or missing references)
		//IL_174d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1752: Unknown result type (might be due to invalid IL or missing references)
		//IL_1757: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2000: Unknown result type (might be due to invalid IL or missing references)
		//IL_2026: Unknown result type (might be due to invalid IL or missing references)
		//IL_2048: Unknown result type (might be due to invalid IL or missing references)
		//IL_204e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2050: Unknown result type (might be due to invalid IL or missing references)
		//IL_2056: Unknown result type (might be due to invalid IL or missing references)
		//IL_205b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Unknown result type (might be due to invalid IL or missing references)
		//IL_2083: Unknown result type (might be due to invalid IL or missing references)
		//IL_2092: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2116: Unknown result type (might be due to invalid IL or missing references)
		//IL_211c: Unknown result type (might be due to invalid IL or missing references)
		//IL_211e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2124: Unknown result type (might be due to invalid IL or missing references)
		//IL_2129: Unknown result type (might be due to invalid IL or missing references)
		//IL_212e: Unknown result type (might be due to invalid IL or missing references)
		//IL_260c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2616: Unknown result type (might be due to invalid IL or missing references)
		//IL_261b: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2600: Unknown result type (might be due to invalid IL or missing references)
		//IL_2605: Unknown result type (might be due to invalid IL or missing references)
		//IL_2836: Unknown result type (might be due to invalid IL or missing references)
		//IL_283b: Unknown result type (might be due to invalid IL or missing references)
		//IL_283e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2843: Unknown result type (might be due to invalid IL or missing references)
		//IL_284d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2852: Unknown result type (might be due to invalid IL or missing references)
		//IL_2857: Unknown result type (might be due to invalid IL or missing references)
		//IL_136b: Unknown result type (might be due to invalid IL or missing references)
		//IL_137a: Unknown result type (might be due to invalid IL or missing references)
		//IL_137f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1400: Unknown result type (might be due to invalid IL or missing references)
		//IL_1407: Unknown result type (might be due to invalid IL or missing references)
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1413: Unknown result type (might be due to invalid IL or missing references)
		//IL_1418: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_130f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1315: Unknown result type (might be due to invalid IL or missing references)
		//IL_1317: Unknown result type (might be due to invalid IL or missing references)
		//IL_1322: Unknown result type (might be due to invalid IL or missing references)
		//IL_132c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1331: Unknown result type (might be due to invalid IL or missing references)
		//IL_1336: Unknown result type (might be due to invalid IL or missing references)
		//IL_1804: Unknown result type (might be due to invalid IL or missing references)
		//IL_1809: Unknown result type (might be due to invalid IL or missing references)
		//IL_182b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1836: Unknown result type (might be due to invalid IL or missing references)
		//IL_178b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1790: Unknown result type (might be due to invalid IL or missing references)
		//IL_179e: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_29df: Unknown result type (might be due to invalid IL or missing references)
		//IL_2932: Unknown result type (might be due to invalid IL or missing references)
		//IL_2937: Unknown result type (might be due to invalid IL or missing references)
		//IL_2945: Unknown result type (might be due to invalid IL or missing references)
		//IL_294b: Unknown result type (might be due to invalid IL or missing references)
		//IL_294d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2958: Unknown result type (might be due to invalid IL or missing references)
		//IL_2962: Unknown result type (might be due to invalid IL or missing references)
		//IL_2967: Unknown result type (might be due to invalid IL or missing references)
		//IL_296c: Unknown result type (might be due to invalid IL or missing references)
		//IL_297a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2980: Unknown result type (might be due to invalid IL or missing references)
		//IL_2982: Unknown result type (might be due to invalid IL or missing references)
		//IL_298c: Unknown result type (might be due to invalid IL or missing references)
		//IL_287d: Unknown result type (might be due to invalid IL or missing references)
		//IL_272b: Unknown result type (might be due to invalid IL or missing references)
		//IL_274a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2750: Unknown result type (might be due to invalid IL or missing references)
		//IL_2795: Unknown result type (might be due to invalid IL or missing references)
		//IL_279b: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_27af: Unknown result type (might be due to invalid IL or missing references)
		//IL_27cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_308d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3097: Unknown result type (might be due to invalid IL or missing references)
		//IL_309c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ffc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4003: Unknown result type (might be due to invalid IL or missing references)
		//IL_4009: Unknown result type (might be due to invalid IL or missing references)
		//IL_4025: Unknown result type (might be due to invalid IL or missing references)
		//IL_4047: Unknown result type (might be due to invalid IL or missing references)
		//IL_404d: Unknown result type (might be due to invalid IL or missing references)
		//IL_404f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4054: Unknown result type (might be due to invalid IL or missing references)
		//IL_405e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4063: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_216d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2172: Unknown result type (might be due to invalid IL or missing references)
		//IL_21af: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2644: Unknown result type (might be due to invalid IL or missing references)
		//IL_2649: Unknown result type (might be due to invalid IL or missing references)
		//IL_266b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2676: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_30da: Unknown result type (might be due to invalid IL or missing references)
		//IL_40af: Unknown result type (might be due to invalid IL or missing references)
		//IL_40b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_40be: Unknown result type (might be due to invalid IL or missing references)
		//IL_409e: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_228a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2299: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_22af: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_22be: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2302: Unknown result type (might be due to invalid IL or missing references)
		//IL_2311: Unknown result type (might be due to invalid IL or missing references)
		//IL_2317: Unknown result type (might be due to invalid IL or missing references)
		//IL_231c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2321: Unknown result type (might be due to invalid IL or missing references)
		//IL_2326: Unknown result type (might be due to invalid IL or missing references)
		//IL_233a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2349: Unknown result type (might be due to invalid IL or missing references)
		//IL_2357: Unknown result type (might be due to invalid IL or missing references)
		//IL_235d: Unknown result type (might be due to invalid IL or missing references)
		//IL_235f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2364: Unknown result type (might be due to invalid IL or missing references)
		//IL_2369: Unknown result type (might be due to invalid IL or missing references)
		//IL_236e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2395: Unknown result type (might be due to invalid IL or missing references)
		//IL_239b: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_23cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2513: Unknown result type (might be due to invalid IL or missing references)
		//IL_2518: Unknown result type (might be due to invalid IL or missing references)
		//IL_2540: Unknown result type (might be due to invalid IL or missing references)
		//IL_2546: Unknown result type (might be due to invalid IL or missing references)
		//IL_2548: Unknown result type (might be due to invalid IL or missing references)
		//IL_2552: Unknown result type (might be due to invalid IL or missing references)
		//IL_2557: Unknown result type (might be due to invalid IL or missing references)
		//IL_255c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_28cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3781: Unknown result type (might be due to invalid IL or missing references)
		//IL_41b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_41c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_41d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_41d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_41db: Unknown result type (might be due to invalid IL or missing references)
		//IL_41e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_41e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_41f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_41fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4201: Unknown result type (might be due to invalid IL or missing references)
		//IL_4227: Unknown result type (might be due to invalid IL or missing references)
		//IL_4249: Unknown result type (might be due to invalid IL or missing references)
		//IL_424f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4251: Unknown result type (might be due to invalid IL or missing references)
		//IL_4257: Unknown result type (might be due to invalid IL or missing references)
		//IL_425c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4261: Unknown result type (might be due to invalid IL or missing references)
		//IL_4284: Unknown result type (might be due to invalid IL or missing references)
		//IL_4293: Unknown result type (might be due to invalid IL or missing references)
		//IL_42a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_42a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_42a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_42b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_42bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_42cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_42f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4316: Unknown result type (might be due to invalid IL or missing references)
		//IL_431c: Unknown result type (might be due to invalid IL or missing references)
		//IL_431e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4324: Unknown result type (might be due to invalid IL or missing references)
		//IL_4329: Unknown result type (might be due to invalid IL or missing references)
		//IL_432e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2200: Unknown result type (might be due to invalid IL or missing references)
		//IL_220b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2215: Unknown result type (might be due to invalid IL or missing references)
		//IL_221a: Unknown result type (might be due to invalid IL or missing references)
		//IL_221f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2241: Unknown result type (might be due to invalid IL or missing references)
		//IL_2247: Unknown result type (might be due to invalid IL or missing references)
		//IL_2249: Unknown result type (might be due to invalid IL or missing references)
		//IL_225d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_364c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3657: Unknown result type (might be due to invalid IL or missing references)
		//IL_3626: Unknown result type (might be due to invalid IL or missing references)
		//IL_362d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3632: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f19: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_379c: Unknown result type (might be due to invalid IL or missing references)
		//IL_37a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_37af: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_37cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_37d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_37d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_416f: Unknown result type (might be due to invalid IL or missing references)
		//IL_417a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4101: Unknown result type (might be due to invalid IL or missing references)
		//IL_4106: Unknown result type (might be due to invalid IL or missing references)
		//IL_4114: Unknown result type (might be due to invalid IL or missing references)
		//IL_411a: Unknown result type (might be due to invalid IL or missing references)
		//IL_411c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4127: Unknown result type (might be due to invalid IL or missing references)
		//IL_4131: Unknown result type (might be due to invalid IL or missing references)
		//IL_4136: Unknown result type (might be due to invalid IL or missing references)
		//IL_413b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3104: Unknown result type (might be due to invalid IL or missing references)
		//IL_3111: Unknown result type (might be due to invalid IL or missing references)
		//IL_312a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3134: Unknown result type (might be due to invalid IL or missing references)
		//IL_3139: Unknown result type (might be due to invalid IL or missing references)
		//IL_3692: Unknown result type (might be due to invalid IL or missing references)
		//IL_369d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_39d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_39dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_39de: Unknown result type (might be due to invalid IL or missing references)
		//IL_39eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_39f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_39f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4376: Unknown result type (might be due to invalid IL or missing references)
		//IL_4381: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3153: Unknown result type (might be due to invalid IL or missing references)
		//IL_3160: Unknown result type (might be due to invalid IL or missing references)
		//IL_317f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3189: Unknown result type (might be due to invalid IL or missing references)
		//IL_318e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_383b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3840: Unknown result type (might be due to invalid IL or missing references)
		//IL_384e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3854: Unknown result type (might be due to invalid IL or missing references)
		//IL_3856: Unknown result type (might be due to invalid IL or missing references)
		//IL_3861: Unknown result type (might be due to invalid IL or missing references)
		//IL_386b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3870: Unknown result type (might be due to invalid IL or missing references)
		//IL_3875: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f68: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_31a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_31cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_31d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_31de: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3da8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3def: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e17: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e91: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ebd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_38bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_38d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_38d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_38eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3904: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3206: Unknown result type (might be due to invalid IL or missing references)
		//IL_3210: Unknown result type (might be due to invalid IL or missing references)
		//IL_3215: Unknown result type (might be due to invalid IL or missing references)
		//IL_3952: Unknown result type (might be due to invalid IL or missing references)
		//IL_3957: Unknown result type (might be due to invalid IL or missing references)
		//IL_3965: Unknown result type (might be due to invalid IL or missing references)
		//IL_396b: Unknown result type (might be due to invalid IL or missing references)
		//IL_396d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3978: Unknown result type (might be due to invalid IL or missing references)
		//IL_3982: Unknown result type (might be due to invalid IL or missing references)
		//IL_3987: Unknown result type (might be due to invalid IL or missing references)
		//IL_398c: Unknown result type (might be due to invalid IL or missing references)
		//IL_326f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3274: Unknown result type (might be due to invalid IL or missing references)
		//IL_3276: Unknown result type (might be due to invalid IL or missing references)
		//IL_3283: Unknown result type (might be due to invalid IL or missing references)
		//IL_328d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3294: Unknown result type (might be due to invalid IL or missing references)
		//IL_329b: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_32ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_32bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_32c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_32c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_32cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_32d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_32dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3315: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c41: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c63: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_339d: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_33cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3405: Unknown result type (might be due to invalid IL or missing references)
		//IL_3407: Unknown result type (might be due to invalid IL or missing references)
		//IL_3411: Unknown result type (might be due to invalid IL or missing references)
		//IL_3447: Unknown result type (might be due to invalid IL or missing references)
		//IL_344c: Unknown result type (might be due to invalid IL or missing references)
		//IL_345a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3460: Unknown result type (might be due to invalid IL or missing references)
		//IL_3462: Unknown result type (might be due to invalid IL or missing references)
		//IL_346d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3477: Unknown result type (might be due to invalid IL or missing references)
		//IL_347c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3481: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_35de: Unknown result type (might be due to invalid IL or missing references)
		//IL_35eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_35f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3601: Unknown result type (might be due to invalid IL or missing references)
		//IL_3521: Unknown result type (might be due to invalid IL or missing references)
		//IL_3526: Unknown result type (might be due to invalid IL or missing references)
		//IL_3534: Unknown result type (might be due to invalid IL or missing references)
		//IL_353a: Unknown result type (might be due to invalid IL or missing references)
		//IL_353c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3547: Unknown result type (might be due to invalid IL or missing references)
		//IL_3551: Unknown result type (might be due to invalid IL or missing references)
		//IL_3556: Unknown result type (might be due to invalid IL or missing references)
		//IL_356a: Unknown result type (might be due to invalid IL or missing references)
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
		StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
		SoundStyle val;
		if (star != null)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 4500f * despawnDistanceMultiplier)
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 4500f * despawnDistanceMultiplier)
				{
					((Entity)npc).velocity.Y -= 0.3f;
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					return false;
				}
			}
			if (Main.expertMode && (double)npc.life < (double)npc.lifeMax * 0.25 && (NPC.AnyNPCs(ModContent.NPCType<PyroCore>()) || NPC.AnyNPCs(ModContent.NPCType<BioCore>()) || NPC.AnyNPCs(ModContent.NPCType<CryoCore>()) || !star.tripleSpawn) && star.tripleSpawnTimer >= 0)
			{
				if (npc.localAI[0] > 0f)
				{
					npc.localAI[0] -= 1f;
				}
				if (npc.localAI[2] > 0f)
				{
					npc.localAI[2] -= 1f;
				}
				if (npc.ai[2] > 60f && npc.ai[2] < 120f)
				{
					npc.ai[2] -= 1f;
				}
				npc.dontTakeDamage = true;
				int e = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
				Dust obj2 = Main.dust[e];
				obj2.velocity += new Vector2(-5f, 4f) + ((Entity)npc).velocity;
				Main.dust[e].noGravity = true;
				e = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.UnitX, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
				Dust obj3 = Main.dust[e];
				obj3.velocity += new Vector2(5f, 4f) + ((Entity)npc).velocity;
				Main.dust[e].noGravity = true;
				return true;
			}
			Lighting.AddLight(((Entity)npc).Center, 0.25f, 0.15f, 0.3f);
			bool inSpace = Main.player[npc.target].ZoneSkyHeight && !bossRush;
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = targetPos - ((Entity)npc).Center;
			bool phase2 = (double)npc.life < (double)npc.lifeMax * (Main.expertMode ? 0.75 : 0.5);
			if (npc.ai[2] > 60f)
			{
				star.animation_laserCannonCount += 3;
			}
			else
			{
				star.animation_laserCannonCount++;
			}
			if (star.animation_laserCannonCount > 4)
			{
				if (++star.animation_laserCannon >= 4)
				{
					star.animation_laserCannon = 0;
				}
				star.animation_laserCannonCount = 0;
			}
			if (++star.animation_eyeCoreCount > 2)
			{
				if (++star.animation_eyeCore >= 8)
				{
					star.animation_eyeCore = 0;
				}
				star.animation_eyeCoreCount = 0;
			}
			if (++star.animation_eyeCoreCount2 > 2)
			{
				if (++star.animation_eyeCore2 >= 12)
				{
					star.animation_eyeCore2 = 0;
				}
				star.animation_eyeCoreCount2 = 0;
			}
			if (Main.expertMode && (double)npc.life < (double)npc.lifeMax * 0.25 && npc.dontTakeDamage && npc.ai[0] < 10f && star.tripleSpawn)
			{
				npc.ai[0] = 10f;
				npc.ai[1] = 0f;
				npc.ai[2] = 0f;
				npc.ai[3] = 1f;
				npc.alpha = 0;
				if (!legendaryMode)
				{
					star.rage = 0;
				}
				npc.chaseable = true;
				npc.behindTiles = false;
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
															if (npc.ai[1] < 210f)
															{
																npc.ai[3] = 1f;
																Gore obj4 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 28f - Vector2.One * 20f, default(Vector2), Main.rand.Next(61, 64), 1f)];
																obj4.velocity = -Utils.RotatedBy(Vector2.UnitY, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) * 8f;
																obj4.scale *= 0.8f;
																if (npc.ai[1] % 2f == 0f)
																{
																	((Entity)npc).velocity = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f);
																}
																else
																{
																	((Entity)npc).velocity = ((Entity)npc).velocity * -1f;
																}
															}
															else if (npc.ai[1] == 210f)
															{
																if (star.tripleSpawnTimer < 600)
																{
																	star.rage = 60;
																}
																if (Main.netMode != 1)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<GravitonOrb>(), GravitonDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																}
																SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
																npc.ai[3] = 0f;
																npc.netUpdate = true;
															}
															else if (Utils.NextBool(Main.rand, 4))
															{
																Gore obj5 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
																obj5.velocity = Utils.RotatedBy(new Vector2(-5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
																obj5.scale *= 0.8f;
																Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)].velocity = Utils.RotatedBy(new Vector2(5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
															}
															if (star.tripleSpawnTimer < 600 && star.rage >= 60)
															{
																star.rage++;
															}
															if (npc.ai[1] % 60f == 0f)
															{
																SoundEngine.PlaySound(ref SoundID.Zombie69, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
															}
															if ((npc.ai[1] += 1f) > 240f)
															{
																npc.ai[0] -= 1f;
																npc.ai[1] = 0f;
																npc.ai[3] = 0f;
																npc.dontTakeDamage = false;
																npc.TargetClosest(true);
																npc.netUpdate = true;
															}
														}
													}
													else
													{
														if (star.rage > 60 && star.rage < 120)
														{
															star.rage++;
														}
														float speedMultiplier = ((star.rage > 0) ? 1.5f : 1f);
														if (npc.ai[1] == 0f)
														{
															star.laserTarget = npc.target + 1;
															npc.ai[3] = 1f;
															npc.localAI[0] = 0f;
															npc.localAI[1] = Utils.ToRotation(shootDir);
															if (Main.netMode != 1)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 3f, -0.5f);
															}
														}
														else if (npc.ai[1] < 60f)
														{
															if (Main.netMode != 1)
															{
																if (npc.ai[1] == 20f)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 3f, 0f);
																}
																if (npc.ai[1] < 40f)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, npc.ai[1] / 40f);
																}
																else if (npc.ai[1] == 40f)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 3f, 0.5f);
																}
															}
															npc.localAI[0] = npc.ai[1];
															npc.localAI[1] = Utils.ToRotation(Utils.SafeNormalize(Vector2.Lerp(Utils.ToRotationVector2(npc.localAI[1]), Vector2.Normalize(shootDir), 0.03f * speedMultiplier), Vector2.UnitY));
															targetPos.Y -= 360f;
															((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.0008f * speedMultiplier;
														}
														else if (npc.ai[1] == 60f)
														{
															npc.localAI[0] = 0f;
															shootDir = Utils.ToRotationVector2(npc.localAI[1]);
															if (Main.netMode != 1)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, shootDir, ModContent.ProjectileType<VaporizingBeam>(), BeamDamage, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, (float)star.laserTarget, 0f);
															}
															val = SoundID.NPCDeath56;
															((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
															((SoundStyle)(ref val)).Pitch = -0.9f;
															((SoundStyle)(ref val)).Volume = 3f;
															SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														}
														else if (masterMode && npc.ai[1] % ((star.rage > 0) ? 20f : 30f) == 0f && Main.netMode != 1)
														{
															shootDir = Utils.NextVector2CircularEdge(Main.rand, 4f, 4f);
															int projCount = (legendaryMode ? 7 : 5);
															for (int i = 0; i < projCount; i++)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.RotatedBy(shootDir, (double)((float)i / (float)projCount * ((float)Math.PI * 2f)), default(Vector2)), ModContent.ProjectileType<VaporizePulse>(), SniperDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 0.2f);
														}
														else if (Utils.NextBool(Main.rand, 4))
														{
															Gore obj6 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 28f - Vector2.One * 20f, default(Vector2), Main.rand.Next(61, 64), 1f)];
															obj6.velocity = -Utils.RotatedBy(Vector2.UnitY, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) * 8f;
															obj6.scale *= 0.8f;
															Gore obj7 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
															obj7.velocity = Utils.RotatedBy(new Vector2(-5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
															obj7.scale *= 0.8f;
															Gore obj8 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
															obj8.velocity = Utils.RotatedBy(new Vector2(5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
															obj8.scale *= 0.8f;
														}
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
														if ((npc.ai[1] += 1f) > 180f)
														{
															npc.ai[0] -= 1f;
															npc.ai[1] = 0f;
															npc.ai[3] = 0f;
															star.laserTarget = 0;
															npc.TargetClosest(true);
															npc.netUpdate = true;
														}
													}
												}
												else
												{
													float speedMultiplier = ((star.rage > 0) ? 1.2f : 1f);
													if (npc.ai[1] < 30f)
													{
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
													}
													else if (npc.ai[1] == 30f || npc.ai[1] == 180f || npc.ai[1] == 270f)
													{
														npc.ai[2] = Math.Sign(shootDir.X);
														npc.netUpdate = true;
													}
													else if (npc.ai[1] < 40f)
													{
														((Entity)npc).velocity = Vector2.UnitX * npc.ai[2] * ((npc.ai[1] - 30f) / 10f) * 20f;
													}
													else if (npc.ai[1] < 50f)
													{
														((Entity)npc).velocity = Vector2.UnitX * npc.ai[2] * (1f - (npc.ai[1] - 40f) / 10f) * 20f;
													}
													else if (npc.ai[1] < 60f)
													{
														((Entity)npc).velocity = Vector2.UnitX * (0f - npc.ai[2]) * ((npc.ai[1] - 50f) / 10f) * 32f;
													}
													else if (npc.ai[1] < 90f)
													{
														((Entity)npc).velocity = Vector2.UnitX * (0f - npc.ai[2]) * 32f;
													}
													else if (npc.ai[1] < 120f || (npc.ai[1] > 180f && npc.ai[1] < 210f) || (npc.ai[1] > 270f && npc.ai[1] < 300f))
													{
														((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - Vector2.UnitX * npc.ai[2] * 960f * despawnDistanceMultiplier * speedMultiplier - ((Entity)npc).Center) * 0.005f * speedMultiplier;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
													}
													else if (npc.ai[1] > 360f)
													{
														if (Math.Abs(shootDir.X) > 1200f)
														{
															((Entity)npc).velocity.X += (float)Math.Sign(shootDir.X) * 0.26f * speedMultiplier;
														}
														((Entity)npc).velocity.X *= 0.94f;
														((Entity)npc).velocity.Y -= 0.12f;
													}
													else
													{
														float interval = 35f;
														if (star.rage > 0)
														{
															interval -= 10f;
														}
														if (npc.ai[1] % interval == 0f)
														{
															if (Main.netMode != 1)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(1f) * (float)Main.rand.Next(-60, 59) * 0.3f), default(Vector2)) * -6f, ModContent.ProjectileType<GravitonCharge>(), GravitonDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, -0.1f);
															}
															npc.ai[3] = 0f;
														}
														else if (npc.ai[1] % interval < interval - 10f && npc.ai[1] % interval > 0f)
														{
															npc.localAI[0] = (npc.ai[1] % 75f - 40f) / 15f;
															if (Main.netMode != 1)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0f);
															}
														}
														else if (npc.ai[1] % interval == 0f)
														{
															npc.ai[3] = 1f;
															SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
														}
														else
														{
															npc.localAI[0] = 0f;
														}
														((Entity)npc).velocity = Vector2.UnitX * npc.ai[2] * 32f * speedMultiplier;
													}
													if (npc.ai[1] > 30f && npc.ai[1] < 90f)
													{
														((Entity)npc).velocity = ((Entity)npc).velocity * speedMultiplier;
													}
													if (npc.ai[1] == 60f)
													{
														SoundEngine.PlaySound(ref SoundID.Item131, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
													}
													else if (npc.ai[1] == 120f || npc.ai[1] == 210f || npc.ai[1] == 300f)
													{
														SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
													}
													if ((npc.ai[1] += 1f) > 420f)
													{
														npc.ai[0] = 3f;
														npc.ai[1] = 0f;
														npc.ai[2] = 0f;
														npc.TargetClosest(true);
														npc.netUpdate = true;
													}
												}
											}
											else
											{
												if (npc.ai[2] < 0f && star.tripleSpawnTimer == 0)
												{
													for (int j = 0; j < 60; j++)
													{
														int e2 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 6, 0f, 0f, 0, default(Color), 1f);
														Main.dust[e2].noGravity = true;
														Dust obj9 = Main.dust[e2];
														obj9.scale *= 2.1f;
														Main.dust[e2].velocity = (Main.dust[e2].position - ((Entity)npc).Center) * 0.15f;
													}
													star.tripleSpawnTimer = 1;
													val = SoundID.DD2_FlameburstTowerShot;
													((SoundStyle)(ref val)).Pitch = -0.1f;
													((SoundStyle)(ref val)).Volume = 2f;
													SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
												}
												else if (npc.ai[2] >= 0f)
												{
													if (npc.ai[2] < 90f)
													{
														targetPos.Y -= 360f;
														((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.0078f;
													}
													else if (npc.ai[2] == 90f)
													{
														((Entity)npc).velocity.X += shootDir.X * 0.1f;
														((Entity)npc).velocity.Y += 16f;
													}
													else if (npc.ai[2] > 90f && npc.ai[2] < 120f)
													{
														((Entity)npc).velocity.X += shootDir.X * 0.0016f * (1f - (npc.ai[2] - 90f) / 30f);
													}
												}
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
												if (npc.ai[2] == 120f)
												{
													if (Main.netMode != 1)
													{
														Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 42f, Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 24f, ModContent.ProjectileType<GravitonOrb>(), BeamDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
													}
													((Entity)npc).velocity.Y -= 16f;
													SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
												}
												else if (npc.ai[2] == 135f)
												{
													for (int k = 0; k < 60; k++)
													{
														int e3 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 6, 0f, 0f, 0, default(Color), 1f);
														Main.dust[e3].noGravity = true;
														Dust obj10 = Main.dust[e3];
														obj10.scale *= 2.1f;
														Main.dust[e3].velocity = (Main.dust[e3].position - ((Entity)npc).Center) * 0.15f;
													}
													star.tripleSpawnTimer = 1;
													val = SoundID.DD2_FlameburstTowerShot;
													((SoundStyle)(ref val)).Pitch = -0.1f;
													((SoundStyle)(ref val)).Volume = 2f;
													SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
												}
												else if (npc.ai[2] > 135f || npc.ai[2] < 0f)
												{
													int e4 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 6, 0f, 0f, 0, default(Color), 1f);
													Main.dust[e4].noGravity = true;
													Dust obj11 = Main.dust[e4];
													obj11.scale *= 2.1f;
													Main.dust[e4].velocity = (Main.dust[e4].position - ((Entity)npc).Center) * 0.05f;
												}
												if ((npc.ai[2] > 120f || npc.ai[2] < 0f) && Utils.NextBool(Main.rand, 4))
												{
													Gore obj12 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
													obj12.velocity = Utils.RotatedBy(new Vector2(-5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
													obj12.scale *= 0.8f;
													Gore obj13 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
													obj13.velocity = Utils.RotatedBy(new Vector2(5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
													obj13.scale *= 0.8f;
												}
												else if (npc.ai[2] >= 60f && npc.ai[2] < 120f)
												{
													val = SoundID.Item15;
													((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
													((SoundStyle)(ref val)).MaxInstances = 100;
													((SoundStyle)(ref val)).Pitch = (npc.ai[2] - 60f) / 60f;
													((SoundStyle)(ref val)).Volume = 0.2f;
													SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
													if (npc.ai[2] < 100f && Main.netMode != 1)
													{
														Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 30f, Utils.RotatedBy(Vector2.UnitY, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.8f), default(Vector2)) * (float)Main.rand.Next(24, 49), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
													}
													int e5 = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One, 2, 2, 62, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 100, default(Color), 2f);
													Dust obj14 = Main.dust[e5];
													obj14.velocity += new Vector2(-5f, 4f) + ((Entity)npc).velocity;
													Main.dust[e5].noGravity = true;
													e5 = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.UnitX, 2, 2, 62, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 100, default(Color), 2f);
													Dust obj15 = Main.dust[e5];
													obj15.velocity += new Vector2(5f, 4f) + ((Entity)npc).velocity;
													Main.dust[e5].noGravity = true;
												}
												npc.ai[2] += Math.Sign(npc.ai[2]);
												if (Math.Abs(npc.ai[2]) > 180f)
												{
													npc.ai[0] = 1f;
													npc.ai[2] = 0f;
													star.tripleSpawnTimer = 0;
													npc.TargetClosest(true);
													npc.netUpdate = true;
												}
											}
										}
										else
										{
											if (npc.ai[1] > 30f)
											{
												if (npc.ai[1] > 200f)
												{
													npc.localAI[2] -= 1f;
												}
												else if (npc.localAI[2] < 10f)
												{
													npc.localAI[2] += 1f;
												}
											}
											if (npc.ai[1] > 40f && npc.ai[1] < 140f && Main.netMode != 1 && npc.ai[1] % (legendaryMode ? 5f : (Main.expertMode ? 10f : 15f)) == 0f)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(4.5f) * (float)Main.rand.Next(-100, 99) * 0.1f), default(Vector2)) * 640f, Vector2.Zero, ModContent.ProjectileType<Stuff>(), VaporizeDamage, 0f, Main.myPlayer, (float)(((Entity)npc).whoAmI + 1), (float)Main.rand.Next(24), 42f);
											}
											if (npc.ai[1] > 30f)
											{
												targetPos.Y -= 240f;
											}
											((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.0015f;
											if (((Vector2)(ref ((Entity)npc).velocity)).Length() > 3f)
											{
												((Entity)npc).velocity = Vector2.Normalize(((Entity)npc).velocity) * 6f;
											}
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
											if (npc.localAI[2] > 0f && npc.ai[1] % 10f == 0f)
											{
												val = SoundID.Item15;
												((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
												((SoundStyle)(ref val)).MaxInstances = 10;
												((SoundStyle)(ref val)).Pitch = -0.6f;
												SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
											}
											if ((npc.ai[1] += 1f) > 210f)
											{
												npc.localAI[2] = 0f;
												npc.ai[3] = 0f - npc.ai[0];
												npc.ai[0] = (phase2 ? 7f : 1f);
												npc.ai[1] = 0f;
												npc.ai[2] = 1f;
												npc.TargetClosest(true);
												npc.netUpdate = true;
											}
										}
									}
									else
									{
										if (npc.ai[2] < 0f && star.tripleSpawnTimer == 0)
										{
											for (int l = 0; l < 60; l++)
											{
												int e6 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 6, 0f, 0f, 0, default(Color), 1f);
												Main.dust[e6].noGravity = true;
												Dust obj16 = Main.dust[e6];
												obj16.scale *= 2.1f;
												Main.dust[e6].velocity = (Main.dust[e6].position - ((Entity)npc).Center) * 0.15f;
											}
											star.tripleSpawnTimer = 1;
											val = SoundID.DD2_FlameburstTowerShot;
											((SoundStyle)(ref val)).Pitch = -0.1f;
											((SoundStyle)(ref val)).Volume = 2f;
											SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										}
										else if (npc.ai[2] >= 0f)
										{
											if (npc.ai[2] < 60f)
											{
												targetPos.Y -= 360f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.0078f;
											}
											else if (npc.ai[2] == 60f)
											{
												((Entity)npc).velocity.X += (targetPos.X + ((Entity)Main.player[npc.target]).velocity.X * 20f - ((Entity)npc).Center.X) * 0.05f;
												((Entity)npc).velocity.Y += 16f;
											}
											else if (npc.ai[2] > 60f && npc.ai[2] < 90f)
											{
												((Entity)npc).velocity.X += shootDir.X * 0.0016f * (1f - (npc.ai[2] - 60f) / 30f);
											}
										}
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
										if (npc.ai[2] == 120f)
										{
											if (Main.netMode != 1)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 42f, Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 5f, ModContent.ProjectileType<MainBeam>(), BeamDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
											}
											val = SoundID.NPCDeath56;
											((SoundStyle)(ref val)).Pitch = -0.9f;
											SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										}
										if ((npc.ai[2] > 120f || npc.ai[2] < 0f) && Utils.NextBool(Main.rand, 4))
										{
											Gore obj17 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
											obj17.velocity = Utils.RotatedBy(new Vector2(-5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
											obj17.scale *= 0.8f;
											Gore obj18 = Main.gore[Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f)];
											obj18.velocity = Utils.RotatedBy(new Vector2(5f, 4f), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)) + ((Entity)npc).velocity;
											obj18.scale *= 0.8f;
										}
										else if (npc.ai[2] >= 60f && npc.ai[2] < 120f)
										{
											val = SoundID.Item15;
											((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
											((SoundStyle)(ref val)).MaxInstances = 100;
											((SoundStyle)(ref val)).Pitch = (npc.ai[2] - 60f) / 60f;
											((SoundStyle)(ref val)).Volume = 0.2f;
											SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
											if (npc.ai[2] < 100f && Main.netMode != 1)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 30f, Utils.RotatedBy(Vector2.UnitY, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.8f), default(Vector2)) * (float)Main.rand.Next(24, 49), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
											}
											int e7 = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One, 2, 2, 62, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 100, default(Color), 2f);
											Dust obj19 = Main.dust[e7];
											obj19.velocity += new Vector2(-5f, 4f) + ((Entity)npc).velocity;
											Main.dust[e7].noGravity = true;
											e7 = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.UnitX, 2, 2, 62, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 100, default(Color), 2f);
											Dust obj20 = Main.dust[e7];
											obj20.velocity += new Vector2(5f, 4f) + ((Entity)npc).velocity;
											Main.dust[e7].noGravity = true;
										}
										npc.ai[2] += Math.Sign(npc.ai[2]);
										if (Math.Abs(npc.ai[2]) > 180f)
										{
											npc.ai[0] = 1f;
											npc.ai[2] = 0f;
											star.tripleSpawnTimer = 0;
											npc.TargetClosest(true);
											npc.netUpdate = true;
										}
									}
								}
								else
								{
									if (npc.ai[1] < 30f)
									{
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
									}
									else if (npc.ai[1] == 30f)
									{
										npc.ai[2] = Math.Sign(shootDir.X);
										npc.netUpdate = true;
									}
									else if (npc.ai[1] < 40f)
									{
										((Entity)npc).velocity = Vector2.UnitX * npc.ai[2] * ((npc.ai[1] - 30f) / 10f) * 20f;
									}
									else if (npc.ai[1] < 50f)
									{
										((Entity)npc).velocity = Vector2.UnitX * npc.ai[2] * (1f - (npc.ai[1] - 40f) / 10f) * 20f;
									}
									else if (npc.ai[1] < 60f)
									{
										((Entity)npc).velocity = Vector2.UnitX * (0f - npc.ai[2]) * ((npc.ai[1] - 50f) / 10f) * 32f;
									}
									else if (npc.ai[1] < 90f)
									{
										((Entity)npc).velocity = Vector2.UnitX * (0f - npc.ai[2]) * 32f;
									}
									else if (npc.ai[1] < 120f)
									{
										((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - Vector2.UnitX * npc.ai[2] * 960f * despawnDistanceMultiplier - ((Entity)npc).Center) * 0.005f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
									}
									else if (npc.ai[1] > 180f)
									{
										if (Math.Abs(shootDir.X) > 1200f)
										{
											((Entity)npc).velocity.X += (float)Math.Sign(shootDir.X) * 0.26f;
										}
										((Entity)npc).velocity.X *= 0.94f;
										((Entity)npc).velocity.Y -= 0.12f;
									}
									else
									{
										((Entity)npc).velocity = Vector2.UnitX * npc.ai[2] * 32f;
									}
									if (npc.ai[1] == 60f)
									{
										SoundEngine.PlaySound(ref SoundID.Item131, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
									}
									else if (npc.ai[1] == 120f)
									{
										SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
									}
									if ((npc.ai[1] += 1f) > 240f)
									{
										npc.ai[3] = 0f - npc.ai[0];
										npc.ai[0] = 1f;
										npc.ai[1] = 0f;
										npc.ai[2] = 0f;
										npc.TargetClosest(true);
										npc.netUpdate = true;
									}
								}
							}
							else
							{
								targetPos.Y -= 360f;
								if (npc.ai[1] < 60f)
								{
									if (npc.ai[1] == 0f)
									{
										SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
									}
									npc.localAI[0] = npc.ai[1];
									npc.ai[3] = 1f;
									((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * MathHelper.Lerp(0.0016f, 0.0078f, MathHelper.Min(npc.ai[1] / 60f, 1f));
								}
								else if (npc.ai[1] < 90f)
								{
									npc.localAI[0] = 0f;
									npc.ai[2] = Utils.ToRotation(shootDir);
								}
								else if (npc.ai[1] % (float)(masterMode ? 2 : 3) == 0f)
								{
									shootDir = Utils.ToRotationVector2(npc.ai[2]);
									shootDir = Utils.RotatedBy(shootDir, (double)((float)Math.Sign(shootDir.X) * (npc.ai[1] - 105f) / 15f * ((float)Math.PI / 2f) * 0.8f), default(Vector2));
									for (int m = 0; m < 4; m++)
									{
										int e8 = Dust.NewDust(((Entity)npc).Center - new Vector2(1f, 5f), 2, 2, 62, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 100, default(Color), 3f);
										Dust obj21 = Main.dust[e8];
										obj21.velocity += shootDir * (float)m;
										Main.dust[e8].noGravity = true;
									}
									if (Main.netMode != 1)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, shootDir * (masterMode ? 15f : 10f), ModContent.ProjectileType<Vaporize>(), VaporizeDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
									val = SoundID.Item33;
									((SoundStyle)(ref val)).Pitch = 0.2f;
									((SoundStyle)(ref val)).MaxInstances = 10;
									((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
									SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
								}
								((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
								if ((npc.ai[1] += 1f) > 120f)
								{
									if (star.tripleSpawn)
									{
										npc.ai[0] -= 1f;
										npc.ai[1] = -60f;
									}
									else if (phase2)
									{
										npc.ai[0] += 1f;
										npc.ai[1] = 30f;
									}
									else
									{
										npc.ai[3] = 0f - npc.ai[0];
										npc.ai[0] = 1f;
										npc.ai[1] = 0f;
									}
									npc.ai[2] = 0f;
									npc.localAI[0] = 0f;
									npc.TargetClosest(true);
									npc.netUpdate = true;
								}
							}
						}
						else
						{
							shootDir = Vector2.Normalize(targetPos + Vector2.UnitY * 4f + ((Entity)Main.player[npc.target]).velocity * (Main.expertMode ? 20f : 6f) - ((Entity)npc).Center);
							targetPos.Y -= 360f;
							((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * MathHelper.Lerp(0.0016f, 0.0078f, MathHelper.Clamp(npc.ai[1] / 60f, 0f, 1f));
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
							if (npc.ai[1] < 0f)
							{
								if ((npc.ai[3] += 1f) >= 60f)
								{
									if (Main.netMode != 1)
									{
										Projectile obj22 = Projectile.NewProjectileDirect(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Vector2.UnitY * 4f, shootDir * 10f, ModContent.ProjectileType<GravitonSurge>(), GravitonDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
										obj22.timeLeft += 120;
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 0.2f);
									}
									npc.ai[3] = 0f;
								}
								npc.localAI[0] = npc.ai[3] % 60f;
							}
							else
							{
								npc.ai[3] = 0f;
								npc.localAI[0] = npc.ai[1] % 60f;
								npc.localAI[1] = Utils.ToRotation(shootDir);
							}
							if (npc.ai[1] > 0f && npc.localAI[0] == 0f)
							{
								if (Main.netMode != 1)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, shootDir * (masterMode ? 9f : 6f), ModContent.ProjectileType<VaporizeBlast>(), SniperDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 0.2f);
								}
								for (int n = 0; n < 16; n++)
								{
									int e9 = Dust.NewDust(((Entity)npc).Center - new Vector2(1f, 5f), 2, 2, 62, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 100, default(Color), 2.5f);
									Dust obj23 = Main.dust[e9];
									obj23.velocity += shootDir * (float)n;
									Main.dust[e9].noGravity = true;
								}
								((Entity)npc).velocity = ((Entity)npc).velocity - shootDir * 4f / despawnDistanceMultiplier;
							}
							if (npc.localAI[0] > 15f && npc.localAI[0] < 40f && Main.netMode != 1)
							{
								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0.1f);
							}
							if ((npc.ai[1] += 1f) > (star.tripleSpawn ? 180f : 240f))
							{
								npc.ai[3] = 0f - npc.ai[0];
								npc.ai[0] = (star.tripleSpawn ? 9f : (phase2 ? 5f : 1f));
								npc.ai[1] = 0f;
								if (npc.ai[0] == 5f)
								{
									npc.ai[2] += 1f;
								}
								npc.localAI[0] = 0f;
								npc.localAI[1] = 0f;
								npc.TargetClosest(true);
								npc.netUpdate = true;
							}
						}
					}
					else
					{
						if (npc.ai[2] == 0f)
						{
							npc.ai[2] = (Utils.NextBool(Main.rand) ? 1 : (-1));
							npc.netUpdate = true;
						}
						if (npc.ai[1] > 0f)
						{
							float num6 = Math.Abs(npc.ai[3]);
							if (num6 != 2f)
							{
								if (num6 != 3f && num6 != 6f)
								{
									if (num6 == 4f)
									{
										if (npc.ai[1] % 75f == 0f)
										{
											if (Main.netMode != 1)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(1f) * (float)Main.rand.Next(-60, 59) * 0.3f), default(Vector2)) * -6f, ModContent.ProjectileType<GravitonCharge>(), GravitonDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, -0.1f);
											}
											npc.ai[3] *= -1f;
										}
										if (npc.ai[1] < (float)(masterMode ? 2 : 3) * 75f)
										{
											if (npc.ai[1] % 75f < 55f && npc.ai[1] % 75f > 40f)
											{
												npc.localAI[0] = (npc.ai[1] % 75f - 40f) / 15f;
												if (Main.netMode != 1)
												{
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0f);
												}
											}
											else if (npc.ai[1] % 75f == 40f)
											{
												npc.ai[3] *= -1f;
												SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
											}
										}
										else
										{
											npc.localAI[0] = 0f;
										}
									}
								}
								else if (Main.netMode != 1)
								{
									if (npc.ai[1] % 60f >= 30f && npc.ai[1] % 10f == 0f)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Normalize(shootDir) * ((!inSpace) ? 9f : 6f), ModContent.ProjectileType<Vaporize>(), VaporizeDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
									if (npc.ai[1] % 60f == 10f)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 3f, -0.6f);
									}
								}
							}
							else if (npc.ai[1] % 45f == 0f)
							{
								if (Main.netMode != 1)
								{
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Normalize(shootDir) * 6f, ModContent.ProjectileType<VaporizePulse>(), VaporizeDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
									Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 0f);
								}
								SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
							}
						}
						targetPos.X += npc.ai[2] * 160f * despawnDistanceMultiplier;
						targetPos.Y -= 240f;
						shootDir = targetPos - ((Entity)npc).Center;
						((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * 0.0016f;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.94f;
						if (((Entity)npc).velocity.X != 0f && Math.Abs(shootDir.X) < Math.Abs(((Entity)npc).velocity.X) + 16f)
						{
							npc.ai[2] *= -1f;
						}
						if ((npc.ai[1] += 1f) > (masterMode ? 180f : 240f))
						{
							List<int> attacks = new List<int> { 2, 3, 4 };
							if (phase2)
							{
								if (Math.Abs(npc.ai[3]) == 4f)
								{
									npc.ai[3] += 1f;
								}
								if (attacks.Remove(4))
								{
									attacks.Add(6);
								}
							}
							attacks.Remove((int)Math.Abs(npc.ai[3]));
							npc.ai[0] = attacks[Main.rand.Next(attacks.Count)];
							npc.ai[1] = 0f;
							npc.ai[2] = 0f;
							npc.ai[3] = 0f;
							if (npc.ai[0] == 2f && legendaryMode)
							{
								npc.ai[1] -= 60f;
							}
							npc.TargetClosest(true);
							npc.netUpdate = true;
						}
					}
				}
				else
				{
					if (npc.ai[1] == 0f)
					{
						((Entity)npc).Center = targetPos - Vector2.UnitY * 600f;
						npc.alpha = 255;
					}
					else
					{
						if (npc.alpha > 0)
						{
							npc.alpha -= 15;
						}
						((Entity)npc).velocity.Y = MathHelper.Lerp(16f, 0f, npc.ai[1] / 60f) / despawnDistanceMultiplier;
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
			}
			int d = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(-72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
			Dust obj24 = Main.dust[d];
			obj24.velocity += new Vector2(-5f, 4f) + ((Entity)npc).velocity;
			Main.dust[d].noGravity = true;
			d = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(72f, 8f), (double)npc.rotation, default(Vector2)) - Vector2.UnitX, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 2f);
			Dust obj25 = Main.dust[d];
			obj25.velocity += new Vector2(5f, 4f) + ((Entity)npc).velocity;
			Main.dust[d].noGravity = true;
		}
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			ScouterCoreBase core = (ScouterCoreBase)(object)((modNPC2 is ScouterCoreBase) ? modNPC2 : null);
			if (core != null)
			{
				core.Timer = 0f;
				core.BeamChargeTimer = 0f;
				core.BeamCooldownTimer = -180f;
				int laserInterval = -180;
				int coreCount = 0;
				bool[] available = new bool[3];
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC scouter = enumerator.Current;
					ModNPC modNPC3 = scouter.ModNPC;
					ScouterCoreBase core2 = (ScouterCoreBase)(object)((modNPC3 is ScouterCoreBase) ? modNPC3 : null);
					if (core2 != null)
					{
						if (core2 is BioCore)
						{
							available[2] = true;
						}
						else if (core2 is CryoCore)
						{
							available[1] = true;
						}
						else if (core2 is PyroCore)
						{
							available[0] = true;
						}
						coreCount++;
					}
					else
					{
						ModNPC modNPC4 = scouter.ModNPC;
						StarScouter star2 = (StarScouter)(object)((modNPC4 is StarScouter) ? modNPC4 : null);
						if (star2 != null && laserInterval == -180)
						{
							laserInterval += star2.tripleSpawnTimer;
						}
					}
				}
				if (!core.spawned)
				{
					if (core is BioCore)
					{
						core.timerOffset = 40;
					}
					else if (core is CryoCore)
					{
						core.timerOffset = 120;
					}
					else if (core is PyroCore)
					{
						core.timerOffset = 200;
					}
					npc.netUpdate = true;
				}
				if (coreCount == 1 && core.timerOffset != 40)
				{
					core.timerOffset = 40;
				}
				else if (coreCount == 2)
				{
					if (!available[1] && core is PyroCore && core.timerOffset != 120)
					{
						core.timerOffset = 120;
					}
					else if (!available[2])
					{
						if (core is CryoCore && core.timerOffset != 40)
						{
							core.timerOffset = 40;
						}
						else if (core is PyroCore && core.timerOffset != 120)
						{
							core.timerOffset = 120;
						}
					}
				}
				if (coreCount < 1)
				{
					coreCount = 1;
				}
				laserInterval = (laserInterval + core.timerOffset) % (240 * coreCount);
				npc.ai[3] = laserInterval % (80 * coreCount);
				if (npc.ai[3] < 40f)
				{
					if (laserInterval < 40)
					{
						npc.localAI[0] = (((float)laserInterval < 35f) ? ((float)laserInterval / 35f) : 0f);
						Vector2 targetPos2 = ((Entity)Main.player[npc.target]).Center;
						targetPos2.Y -= 240f;
						if (laserInterval < 20 && Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 16f, Utils.RotatedBy(Vector2.UnitY, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.8f), default(Vector2)) * (float)Main.rand.Next(12, 17), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
						}
						if (laserInterval < 25)
						{
							((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos2 - ((Entity)npc).Center) * 0.0096f;
						}
						else if (laserInterval < 35)
						{
							((Entity)npc).velocity = ((Entity)npc).velocity * (1f - (float)(laserInterval - 25) * 0.1f);
						}
						else if (laserInterval == 35 && Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Bottom + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 16f, Vector2.UnitY * 16f, core.beamType, SniperDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						if (laserInterval == 35)
						{
							SoundEngine.PlaySound(ref SoundID.NPCDeath56, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						}
						else if (laserInterval < 35)
						{
							val = SoundID.Item15;
							((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
							((SoundStyle)(ref val)).MaxInstances = 100;
							((SoundStyle)(ref val)).Pitch = MathHelper.Lerp(-0.4f, 0.4f, (float)laserInterval / 35f);
							((SoundStyle)(ref val)).Volume = 0.1f;
							SoundEngine.PlaySound(ref val, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						}
					}
					else if (npc.ai[3] >= 5f && (int)(npc.ai[3] - 5f) % 10 == 0 && npc.ai[3] < 30f)
					{
						Vector2 offset = Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 6f * npc.scale;
						Vector2 shootDir2 = Vector2.Normalize(((Entity)Main.player[npc.target]).Center + ((Entity)Main.player[npc.target]).velocity * 20f - offset - ((Entity)npc).Center);
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + offset + shootDir2 * 16f, shootDir2 * ((Main.player[npc.target].ZoneSkyHeight && !bossRush) ? 12f : 16f), core.vaporizeType, VaporizeDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						((Entity)npc).velocity = ((Entity)npc).velocity - shootDir2 / despawnDistanceMultiplier;
					}
					Lighting.AddLight(((Entity)npc).Center, core.lightColor);
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.94f;
				}
				else
				{
					npc.localAI[0] = 0f;
				}
				int d2 = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(-26f, 6f), (double)npc.rotation, default(Vector2)) - Vector2.One, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1.5f);
				Dust obj26 = Main.dust[d2];
				obj26.velocity += new Vector2(-5f, 2f) + ((Entity)npc).velocity;
				Main.dust[d2].noGravity = true;
				d2 = Dust.NewDust(((Entity)npc).Center + Utils.RotatedBy(new Vector2(26f, 6f), (double)npc.rotation, default(Vector2)) - Vector2.UnitX, 2, 2, 31, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 150, default(Color), 1.5f);
				Dust obj27 = Main.dust[d2];
				obj27.velocity += new Vector2(5f, 2f) + ((Entity)npc).velocity;
				Main.dust[d2].noGravity = true;
				return npc.ai[3] > 40f;
			}
		}
		return false;
	}

	public override void AI(NPC npc)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
		if (star == null || star.tripleSpawn)
		{
			return;
		}
		if (Main.netMode != 1)
		{
			if (star.tripleSpawnTimer == 175)
			{
				Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 4f, Vector2.Zero, ModContent.ProjectileType<GravitonBoom>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			else if (star.tripleSpawnTimer < 170 && star.tripleSpawnTimer % 5 == 0)
			{
				Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height) / 2f, Vector2.Zero, ModContent.ProjectileType<VaporizeBoom>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		npc.dontTakeDamage = star.tripleSpawnTimer > 0 && star.tripleSpawnTimer < 180;
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumRework.Disabled && npc.ModNPC is StarScouter && npc.ai[2] >= 60f)
		{
			npc.ai[2] *= -1f;
			((Entity)npc).velocity = Vector2.Normalize(((Entity)npc).Center - ((Entity)player).Center) * 8f;
			npc.netUpdate = true;
		}
	}

	public override bool PreDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).PreDraw(npc, sprite, screenPosition, lightColor);
		}
		Vector2 center = ((Entity)npc).Center - screenPosition;
		ModNPC modNPC = npc.ModNPC;
		StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
		if (star != null)
		{
			if (npc.localAI[2] > 0f)
			{
				Texture2D texture = ModContent.Request<Texture2D>("Terraria/Images/Extra_27", (AssetRequestMode)2).Value;
				center.Y -= 10f;
				for (int i = 0; i < 4; i++)
				{
					float size = Main.GlobalTimeWrappedHourly;
					size = size * 20f - (float)(int)(size * 20f) * 20f - (float)i * 5f;
					if (size > 20f)
					{
						size -= (float)(int)(size / 20f) * 20f;
					}
					if (size < -20f)
					{
						size += (float)(int)((0f - size) / 20f) * 20f;
					}
					size *= -0.5f;
					sprite.Draw(texture, center + Vector2.UnitY * 24f * npc.scale, (Rectangle?)null, new Color(189, 48, 255, 0) * MathHelper.Lerp(npc.localAI[2] / 10f, 0f, size * 0.1f), (float)Math.PI / 2f, new Vector2(10f, 48f), npc.scale * size, (SpriteEffects)0, 0f);
				}
				center.Y += 10f;
			}
			if (!star.tripleSpawn && npc.ai[3] < 1f && npc.ai[2] >= 60f && npc.ai[2] < 120f)
			{
				Texture2D texture2 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Ray", (AssetRequestMode)2).Value;
				float fade = npc.ai[2] - 60f;
				fade /= 60f;
				if (fade > 1f)
				{
					fade = 1f;
				}
				center.Y += 30f * npc.scale;
				sprite.Draw(texture2, center, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, 0f, new Vector2((float)(texture2.Width / 2), 0f), new Vector2(2f, 0.5f * fade) * npc.scale, (SpriteEffects)2, 0f);
			}
		}
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			ScouterCoreBase core = (ScouterCoreBase)(object)((modNPC2 is ScouterCoreBase) ? modNPC2 : null);
			if (core != null)
			{
				Texture2D texture3 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Ray", (AssetRequestMode)2).Value;
				float fade2 = npc.localAI[0];
				if (fade2 > 1f)
				{
					fade2 = 1f;
				}
				center.Y += (float)((Entity)npc).height * 0.5f;
				sprite.Draw(texture3, center, (Rectangle?)null, new Color((int)(core.lightColor.X * 255f), (int)(core.lightColor.Y * 255f), (int)(core.lightColor.Z * 255f), 0) * fade2, 0f, new Vector2((float)(texture3.Width / 2), 0f), new Vector2(1.5f, 0.25f * fade2) * npc.scale, (SpriteEffects)2, 0f);
			}
		}
		return true;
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

	public override void PostDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		Vector2 center = ((Entity)npc).Center - screenPosition;
		ModNPC modNPC = npc.ModNPC;
		StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
		if (star != null)
		{
			if (ModContent.GetInstance<ReworkConfig>().starScouterEnrageVisuals && npc.alpha == 0 && star.rage > 60 && star.tripleSpawnTimer > 180)
			{
				sprite.Draw(ModContent.Request<Texture2D>(((ModNPC)star).Texture + "_Glow2", (AssetRequestMode)2).Value, ((Entity)npc).Center - screenPosition, (Rectangle?)npc.frame, Color.White, npc.rotation, new Vector2(93f, 46f), npc.scale, (SpriteEffects)0, 0f);
			}
			if (npc.localAI[0] > 0f)
			{
				if (npc.ai[3] < 1f || star.laserTarget > 0)
				{
					Texture2D texture = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Ray", (AssetRequestMode)2).Value;
					float fade = npc.localAI[0] / 60f;
					lightColor = Color.Lerp(new Color(227, 168, 255, 0), new Color(189, 48, 255, 0), fade) * fade * fade * fade;
					center.Y -= 4f * npc.scale;
					Vector2 offset = Utils.ToRotationVector2(npc.localAI[1]);
					center += offset * 12f;
					sprite.Draw(texture, center, (Rectangle?)new Rectangle(0, 0, texture.Width, texture.Height - 1), lightColor, npc.localAI[1] - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, (float)(texture.Height - 1)), new Vector2(npc.scale, 0.25f) * 0.5f, (SpriteEffects)0, 0f);
					sprite.Draw(texture, center, (Rectangle?)new Rectangle(0, texture.Height - 1, texture.Width, 1), lightColor, npc.localAI[1] - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(npc.scale * 0.5f, 1000f), (SpriteEffects)0, 0f);
					sprite.Draw(texture, center + offset * 1000f, (Rectangle?)new Rectangle(0, 0, texture.Width, texture.Height - 1), lightColor, npc.localAI[1] + (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, (float)(texture.Height - 1)), new Vector2(npc.scale, 0.25f) * 0.5f, (SpriteEffects)0, 0f);
				}
				if (npc.ai[3] > 0f || star.laserTarget > 0)
				{
					Texture2D texture2 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value;
					float spin = (float)Math.PI * npc.localAI[0] / 60f;
					float fade2 = (float)Math.Sin(spin);
					lightColor = Color.Lerp(new Color(227, 168, 255, 0), new Color(189, 48, 255, 0), fade2) * fade2;
					center.Y -= 4f * npc.scale;
					sprite.Draw(texture2, center, (Rectangle?)null, lightColor, spin, Utils.Size(texture2) * 0.5f, 1f, (SpriteEffects)0, 0f);
				}
			}
			if (!ModContent.GetInstance<ReworkConfig>().starScouterEnrageText || star.rage <= 60 || star.rage >= 120)
			{
				return;
			}
			for (int k = 0; k <= 4; k++)
			{
				string text = "ENRAGED!";
				DynamicSpriteFont font = FontAssets.MouseText.Value;
				float lerp = MathHelper.Min(1f, ((float)star.rage - 60f) / 15f) + MathHelper.Max(0f, ((float)star.rage - 105f) / 15f);
				Vector2 textPos = ((Entity)Main.LocalPlayer).Center - screenPosition - font.MeasureString(text) / 2f - Vector2.UnitY * lerp * 48f;
				lerp = MathHelper.Min(1f, ((float)star.rage - 60f) / 15f) * MathHelper.Lerp(1f, 0f, MathHelper.Max(0f, ((float)star.rage - 105f) / 15f));
				if (k < 4)
				{
					textPos += Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI / 2f * (float)k), default(Vector2)) * lerp;
				}
				DynamicSpriteFontExtensionMethods.DrawString(sprite, font, text, textPos, ((k == 4) ? Color.Red : Color.Black) * lerp);
			}
		}
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			ScouterCoreBase core = (ScouterCoreBase)(object)((modNPC2 is ScouterCoreBase) ? modNPC2 : null);
			if (core != null && npc.ai[3] < 35f)
			{
				Texture2D texture3 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value;
				float spin2 = (npc.ai[3] - 5f) % 10f / 10f;
				float fade3 = (float)Math.Sin((float)Math.PI * spin2) * 2f;
				lightColor = new Color((int)(core.lightColor.X * 255f), (int)(core.lightColor.Y * 255f), (int)(core.lightColor.Z * 255f)) * fade3;
				((Color)(ref lightColor)).A = 0;
				center.Y += 6f * npc.scale;
				sprite.Draw(texture3, center, (Rectangle?)null, lightColor, 0f, Utils.Size(texture3) * 0.5f, new Vector2(1.25f, 0.75f) * (1f - spin2 + 1f), (SpriteEffects)0, 0f);
			}
		}
	}
}
