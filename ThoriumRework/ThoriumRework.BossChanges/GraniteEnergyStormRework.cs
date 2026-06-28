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
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.Projectiles.Boss;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class GraniteEnergyStormRework : GlobalNPC
{
	internal static bool lastHitEnergyStormShield = false;

	public static int SuperSurgeDamage = 35;

	public static int SpikeDamage = 16;

	public static int GraniteDamage = 17;

	public static int ConduitDamage = 18;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().ges;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!(npc.ModNPC is GraniteEnergyStorm) && !(npc.ModNPC is CoalescedEnergy) && !(npc.ModNPC is EncroachingEnergy))
		{
			return npc.ModNPC is EnergyConduit;
		}
		return true;
	}

	public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
	{
		if (!ThoriumRework.Disabled)
		{
			if (npc.ModNPC is CoalescedEnergy)
			{
				npc.lifeMax *= 5;
			}
			else if (npc.ModNPC is EncroachingEnergy)
			{
				npc.lifeMax *= 8;
			}
		}
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is GraniteEnergyStorm))
		{
			return;
		}
		lastHitEnergyStormShield = false;
		SuperSurgeDamage = 35;
		SpikeDamage = 16;
		GraniteDamage = 17;
		ConduitDamage = 18;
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
				SuperSurgeDamage *= 5;
				SpikeDamage *= 4;
				GraniteDamage *= 3;
				ConduitDamage *= 3;
			}
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_3513: Unknown result type (might be due to invalid IL or missing references)
		//IL_351f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3524: Unknown result type (might be due to invalid IL or missing references)
		//IL_3504: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_3770: Unknown result type (might be due to invalid IL or missing references)
		//IL_377c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3781: Unknown result type (might be due to invalid IL or missing references)
		//IL_3553: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_3543: Unknown result type (might be due to invalid IL or missing references)
		//IL_354a: Unknown result type (might be due to invalid IL or missing references)
		//IL_354f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b59: Expected O, but got Unknown
		//IL_3b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_38d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_38df: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_37a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3575: Unknown result type (might be due to invalid IL or missing references)
		//IL_357a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c77: Expected O, but got Unknown
		//IL_3c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c88: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c09: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_38fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3901: Unknown result type (might be due to invalid IL or missing references)
		//IL_3906: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_35dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3586: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_38cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_38d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3811: Unknown result type (might be due to invalid IL or missing references)
		//IL_3816: Unknown result type (might be due to invalid IL or missing references)
		//IL_381a: Unknown result type (might be due to invalid IL or missing references)
		//IL_381f: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_39af: Unknown result type (might be due to invalid IL or missing references)
		//IL_39b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_39be: Unknown result type (might be due to invalid IL or missing references)
		//IL_3937: Unknown result type (might be due to invalid IL or missing references)
		//IL_393c: Unknown result type (might be due to invalid IL or missing references)
		//IL_393f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3944: Unknown result type (might be due to invalid IL or missing references)
		//IL_394e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3953: Unknown result type (might be due to invalid IL or missing references)
		//IL_3958: Unknown result type (might be due to invalid IL or missing references)
		//IL_395f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3969: Unknown result type (might be due to invalid IL or missing references)
		//IL_396e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3974: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_36b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_36bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_36cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3620: Unknown result type (might be due to invalid IL or missing references)
		//IL_3625: Unknown result type (might be due to invalid IL or missing references)
		//IL_3628: Unknown result type (might be due to invalid IL or missing references)
		//IL_362d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3637: Unknown result type (might be due to invalid IL or missing references)
		//IL_363c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3641: Unknown result type (might be due to invalid IL or missing references)
		//IL_3648: Unknown result type (might be due to invalid IL or missing references)
		//IL_3652: Unknown result type (might be due to invalid IL or missing references)
		//IL_3657: Unknown result type (might be due to invalid IL or missing references)
		//IL_365d: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_134b: Unknown result type (might be due to invalid IL or missing references)
		//IL_134d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1352: Unknown result type (might be due to invalid IL or missing references)
		//IL_3837: Unknown result type (might be due to invalid IL or missing references)
		//IL_383e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3844: Unknown result type (might be due to invalid IL or missing references)
		//IL_384b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_386e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_1449: Unknown result type (might be due to invalid IL or missing references)
		//IL_144e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1455: Unknown result type (might be due to invalid IL or missing references)
		//IL_145a: Unknown result type (might be due to invalid IL or missing references)
		//IL_145f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1466: Unknown result type (might be due to invalid IL or missing references)
		//IL_1470: Unknown result type (might be due to invalid IL or missing references)
		//IL_1475: Unknown result type (might be due to invalid IL or missing references)
		//IL_1376: Unknown result type (might be due to invalid IL or missing references)
		//IL_138a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_11eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1195: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11de: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Unknown result type (might be due to invalid IL or missing references)
		//IL_1511: Unknown result type (might be due to invalid IL or missing references)
		//IL_1518: Unknown result type (might be due to invalid IL or missing references)
		//IL_151d: Unknown result type (might be due to invalid IL or missing references)
		//IL_153e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1549: Unknown result type (might be due to invalid IL or missing references)
		//IL_171e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1733: Unknown result type (might be due to invalid IL or missing references)
		//IL_1739: Unknown result type (might be due to invalid IL or missing references)
		//IL_173e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1748: Unknown result type (might be due to invalid IL or missing references)
		//IL_174d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1752: Unknown result type (might be due to invalid IL or missing references)
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_1763: Unknown result type (might be due to invalid IL or missing references)
		//IL_1768: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1157: Unknown result type (might be due to invalid IL or missing references)
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1210: Unknown result type (might be due to invalid IL or missing references)
		//IL_121b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2007: Unknown result type (might be due to invalid IL or missing references)
		//IL_2011: Unknown result type (might be due to invalid IL or missing references)
		//IL_2016: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_223c: Unknown result type (might be due to invalid IL or missing references)
		//IL_223e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_26db: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2705: Unknown result type (might be due to invalid IL or missing references)
		//IL_270a: Unknown result type (might be due to invalid IL or missing references)
		//IL_270f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2716: Unknown result type (might be due to invalid IL or missing references)
		//IL_2720: Unknown result type (might be due to invalid IL or missing references)
		//IL_2725: Unknown result type (might be due to invalid IL or missing references)
		//IL_276a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3264: Unknown result type (might be due to invalid IL or missing references)
		//IL_326e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_124e: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Unknown result type (might be due to invalid IL or missing references)
		//IL_127f: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2200: Unknown result type (might be due to invalid IL or missing references)
		//IL_220a: Unknown result type (might be due to invalid IL or missing references)
		//IL_220f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2214: Unknown result type (might be due to invalid IL or missing references)
		//IL_268e: Unknown result type (might be due to invalid IL or missing references)
		//IL_269a: Unknown result type (might be due to invalid IL or missing references)
		//IL_269f: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f11: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2402: Unknown result type (might be due to invalid IL or missing references)
		//IL_241a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2424: Expected O, but got Unknown
		//IL_242c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2431: Unknown result type (might be due to invalid IL or missing references)
		//IL_2461: Unknown result type (might be due to invalid IL or missing references)
		//IL_2466: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ebd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2530: Unknown result type (might be due to invalid IL or missing references)
		//IL_2544: Unknown result type (might be due to invalid IL or missing references)
		//IL_25cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2297: Unknown result type (might be due to invalid IL or missing references)
		//IL_229c: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3356: Unknown result type (might be due to invalid IL or missing references)
		//IL_336e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3373: Unknown result type (might be due to invalid IL or missing references)
		//IL_3378: Unknown result type (might be due to invalid IL or missing references)
		//IL_3300: Unknown result type (might be due to invalid IL or missing references)
		//IL_3318: Unknown result type (might be due to invalid IL or missing references)
		//IL_331d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2603: Unknown result type (might be due to invalid IL or missing references)
		//IL_2609: Unknown result type (might be due to invalid IL or missing references)
		//IL_260b: Unknown result type (might be due to invalid IL or missing references)
		//IL_261b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2620: Unknown result type (might be due to invalid IL or missing references)
		//IL_2625: Unknown result type (might be due to invalid IL or missing references)
		//IL_2345: Unknown result type (might be due to invalid IL or missing references)
		//IL_234a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2362: Unknown result type (might be due to invalid IL or missing references)
		//IL_2368: Unknown result type (might be due to invalid IL or missing references)
		//IL_236a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2374: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_2645: Unknown result type (might be due to invalid IL or missing references)
		//IL_264f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2654: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3133: Unknown result type (might be due to invalid IL or missing references)
		//IL_3138: Unknown result type (might be due to invalid IL or missing references)
		//IL_313a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3034: Unknown result type (might be due to invalid IL or missing references)
		//IL_3040: Unknown result type (might be due to invalid IL or missing references)
		//IL_308c: Unknown result type (might be due to invalid IL or missing references)
		//IL_309f: Unknown result type (might be due to invalid IL or missing references)
		//IL_30a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_314e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3184: Unknown result type (might be due to invalid IL or missing references)
		//IL_3189: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb8: Expected O, but got Unknown
		//IL_2bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c33: Unknown result type (might be due to invalid IL or missing references)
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
		GraniteEnergyStorm ges = (GraniteEnergyStorm)(object)((modNPC is GraniteEnergyStorm) ? modNPC : null);
		bool lightning;
		if (ges != null)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || (!bossRush && ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier))
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || (!bossRush && ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier))
				{
					((Entity)npc).velocity.Y += 0.3f;
					if (npc.timeLeft > 20)
					{
						npc.timeLeft = 20;
					}
					return false;
				}
			}
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = targetPos - ((Entity)npc).Center;
			lightning = false;
			float num5 = npc.ai[0];
			if (num5 != 0f)
			{
				if (num5 != 1f)
				{
					if (num5 != 2f)
					{
						if (num5 != 3f)
						{
							if (num5 != 3.5f)
							{
								if (num5 != 4f)
								{
									if (num5 != 5f && num5 != 4.5f)
									{
										if (num5 != 5.5f)
										{
											if (num5 != 6f)
											{
												if (num5 != 6.5f)
												{
													if (num5 == 7f)
													{
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
														npc.rotation += (float)((Entity)npc).direction * 0.3f * ((float)Math.PI / 4f) * (1f - npc.ai[1] / 240f);
														if (Main.netMode != 1 && (npc.ai[1] += 1f) % 5f == 0f)
														{
															if (npc.ai[1] % 15f == 0f)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height), Vector2.Zero, ModContent.ProjectileType<GraniteBurst>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
															else
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height), Vector2.Zero, ModContent.ProjectileType<EnergyBurst>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
															}
														}
														if ((npc.ai[1] += 1f) > 240f)
														{
															npc.StrikeInstantKill();
															npc.netUpdate = true;
														}
													}
												}
												else
												{
													if (npc.ai[1] == 0f)
													{
														if (npc.localAI[0] == 0f && npc.localAI[1] == 0f)
														{
															Vector2 center = GetCenterOfRoom(targetPos, 1600);
															npc.localAI[0] = center.X;
															npc.localAI[1] = center.Y;
														}
														((Entity)npc).velocity = ((Entity)npc).velocity + (new Vector2(npc.localAI[0], npc.localAI[1]) - ((Entity)npc).Center) * 0.0028f;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
														npc.rotation += 0.23561947f * (float)((Entity)npc).direction;
														if (!(((Entity)npc).Distance(new Vector2(npc.localAI[0], npc.localAI[1])) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 16f))
														{
															goto IL_33d1;
														}
														npc.localAI[0] = 0f;
														npc.localAI[1] = 0f;
													}
													if (Main.netMode != 1)
													{
														if (npc.ai[1] % 120f == 2f)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 1f);
														}
														else if (npc.ai[1] % 120f > 2f && npc.ai[1] % 120f < (legendaryMode ? 10f : (masterMode ? 8f : 6f)))
														{
															int s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<EnergyConduit>(), 0, (float)(((Entity)npc).whoAmI + 1), 0f, 0f, 0f, 255);
															((Entity)Main.npc[s]).velocity = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f) * (float)Main.rand.Next(8, 17);
															if (Main.netMode == 2 && s < 200)
															{
																NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
															}
														}
														else if (npc.ai[1] % 10f == 0f && npc.ai[1] % 120f > 50f && npc.ai[1] % 120f < 110f)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Normalize(shootDir) * (masterMode ? 16f : 12f), ModContent.ProjectileType<GraniteCharge>(), GraniteDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 0f);
														}
													}
													((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
													npc.rotation += (float)((Entity)npc).direction * 0.3f * ((float)Math.PI / 4f);
													if ((npc.ai[1] += 1f) > 480f)
													{
														if (ges.rage >= 2700)
														{
															npc.ai[0] = 0f;
														}
														else
														{
															npc.ai[0] -= 3f;
														}
														npc.ai[1] = 0f;
														npc.TargetClosest(true);
														npc.netUpdate = true;
													}
												}
											}
											else
											{
												if (npc.ai[1] == 0f)
												{
													if (npc.localAI[0] == 0f && npc.localAI[1] == 0f)
													{
														Vector2 center2 = GetCenterOfRoom(targetPos, 1600);
														npc.localAI[0] = center2.X;
														npc.localAI[1] = center2.Y;
													}
													npc.ai[2] = 56f;
													npc.ai[3] = 104f;
													((Entity)npc).velocity = ((Entity)npc).velocity + (new Vector2(npc.localAI[0], npc.localAI[1]) - ((Entity)npc).Center) * 0.0028f;
													((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
													GraniteEnergyStorm obj2 = ges;
													obj2.scalePulse += (float)((Entity)npc).direction;
													npc.rotation += 0.23561947f * (float)((Entity)npc).direction;
													if (!(((Entity)npc).Distance(new Vector2(npc.localAI[0], npc.localAI[1])) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 16f))
													{
														goto IL_33d1;
													}
													npc.localAI[0] = 0f;
													npc.localAI[1] = 0f;
												}
												if (npc.ai[1] > 575f)
												{
													float lerp = (npc.ai[1] - 575f) / 15f;
													GraniteEnergyStorm obj3 = ges;
													obj3.scalePulse += lerp * (float)((Entity)npc).direction;
													npc.rotation += 0.23561947f * (float)((Entity)npc).direction * lerp;
												}
												else if (npc.ai[1] > 540f)
												{
													GraniteEnergyStorm obj4 = ges;
													obj4.scalePulse += MathHelper.Max(0f, 1f - (npc.ai[1] - 530f) / 35f) * 0.25f * (float)((Entity)npc).direction;
													npc.rotation += 0.47123894f * (float)((Entity)npc).direction * MathHelper.Max(0f, 1f - (npc.ai[1] - 540f) / 35f);
												}
												else if (npc.ai[1] < 60f)
												{
													GraniteEnergyStorm obj5 = ges;
													obj5.scalePulse += MathHelper.Max(0f, 1f - npc.ai[1] / 60f) * (float)((Entity)npc).direction;
													npc.rotation += 0.23561947f * (float)((Entity)npc).direction * MathHelper.Max(0f, 1f - npc.ai[1] / 60f);
												}
												else
												{
													GraniteEnergyStorm obj6 = ges;
													obj6.scalePulse += MathHelper.Min(1f, (npc.ai[1] - 60f) / 60f) * 0.25f * (float)((Entity)npc).direction;
													npc.rotation += 0.47123894f * (float)((Entity)npc).direction * MathHelper.Min(1f, (npc.ai[1] - 60f) / 60f);
												}
												if (npc.ai[1] > 545f && npc.ai[1] < 575f)
												{
													float lerp2 = (npc.ai[1] - 545f) / 30f;
													npc.ai[3] = MathHelper.Lerp(npc.ai[3], 104f, lerp2 * lerp2 * lerp2);
												}
												else if (npc.ai[1] > 75f && npc.ai[1] < 545f)
												{
													float length = ((Vector2)(ref shootDir)).Length();
													npc.ai[3] += Math.Sign(length - npc.ai[3]);
													float lerp3 = (npc.ai[1] - 75f) % 60f;
													if (npc.ai[1] <= 495f)
													{
														if (lerp3 < 2f)
														{
															npc.ai[2] = Utils.ToRotation(shootDir);
															if (lerp3 == 1f)
															{
																SoundEngine.PlaySound(ref SoundID.Item93, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
															}
														}
														else if (lerp3 > 55f)
														{
															npc.rotation -= 0.23561947f * (float)((Entity)npc).direction * (float)Math.Cos((float)Math.PI * lerp3 / 5f);
														}
														else if (lerp3 > 30f)
														{
															npc.rotation += (float)Math.PI / 20f * (float)((Entity)npc).direction;
															shootDir = Utils.ToRotationVector2(npc.ai[2]);
															if (Main.netMode != 1)
															{
																Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, shootDir * 32f, ModContent.ProjectileType<EnergySurge>(), SuperSurgeDamage, 0f, Main.myPlayer, npc.ai[2], 0f, 0f);
															}
															((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
															if (npc.ai[1] % 3f == 0f)
															{
																Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, shootDir, 12f, 6f, 20, 2400f, "Mega Granite Surge"));
																SoundEngine.PlaySound(ref SoundID.DD2_LightningAuraZap, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
															}
															if (lerp3 == 35f)
															{
																if (Main.netMode != 1 && AnyOrbiters(((Entity)npc).whoAmI, encroaching: false) < 3)
																{
																	for (int i = 0; i < 9; i++)
																	{
																		Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(Vector2.Normalize(shootDir), (double)((float)i / 9f * ((float)Math.PI * 2f)), default(Vector2)) * -7f, ModContent.ProjectileType<GraniteCharge>(), GraniteDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
																	}
																}
																if (Main.netMode != 2)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)Main.LocalPlayer).Center, Vector2.Zero, ModContent.ProjectileType<Flash>(), 0, 0f, Main.myPlayer, 15f, 0.5f, 0f);
																}
															}
														}
														else if (lerp3 <= 30f)
														{
															if (lerp3 == 30f)
															{
																SoundEngine.PlaySound(ref SoundID.Item92, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
															}
															if (Main.netMode != 1)
															{
																if (lerp3 == 30f)
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 2f);
																}
																else
																{
																	Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0.5f);
																}
															}
															npc.rotation += (float)Math.PI / 20f * (float)((Entity)npc).direction * lerp3 / 30f;
														}
													}
													lightning = lerp3 > 0f && lerp3 < 50f && npc.ai[1] <= 495f;
												}
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
												if ((npc.ai[1] += 1f) > 600f)
												{
													npc.ai[0] -= 1f;
													if (Utils.NextBool(Main.rand, 2))
													{
														npc.ai[0] -= 2f;
													}
													npc.ai[1] = 0f;
													npc.ai[2] = 0f;
													npc.ai[3] = 0f;
													npc.netUpdate = true;
													npc.TargetClosest(true);
												}
											}
										}
										else
										{
											if (npc.ai[1] == 0f)
											{
												npc.ai[2] = Main.rand.Next(2) * 2 - 1;
												npc.netUpdate = true;
											}
											if ((npc.ai[1] += 1f) > 480f)
											{
												if (ges.rage >= 2700)
												{
													npc.ai[0] = 0f;
												}
												else
												{
													npc.ai[0] += 1f;
												}
												npc.ai[1] = 0f;
												npc.ai[2] = 0f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.02f;
												npc.TargetClosest(true);
												npc.netUpdate = true;
											}
											else
											{
												bool tooFar = ((Vector2)(ref shootDir)).Length() > 480f;
												shootDir = Vector2.Normalize(shootDir);
												if (npc.ai[1] % 60f == 0f)
												{
													if (Main.netMode != 1)
													{
														npc.ai[2] = Main.rand.Next(2) * 2 - 1;
														npc.netUpdate = true;
														for (int j = 0; j < 4; j++)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(Vector2.UnitX, (double)(npc.rotation + (float)Math.PI / 2f * (float)j), default(Vector2)) * 7.5f, ModContent.ProjectileType<EnergySurgeTelegraph>(), 0, 0f, Main.myPlayer, npc.rotation + (float)Math.PI / 2f * (float)j, 0f, bossRush ? 30f : (legendaryMode ? 50f : (masterMode ? 60f : (Main.expertMode ? 100f : 150f))));
														}
														for (int k = 0; k < 4; k++)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(Vector2.UnitX, (double)(npc.rotation + (float)Math.PI / 2f * (float)k), default(Vector2)) * 10f, ModContent.ProjectileType<EnergySurge>(), GraniteDamage, 0f, Main.myPlayer, npc.rotation + (float)Math.PI / 2f * (float)k, 0f, bossRush ? 30f : (legendaryMode ? 50f : (masterMode ? 60f : (Main.expertMode ? 100f : 150f))));
														}
													}
													if (Main.netMode != 2)
													{
														Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, shootDir, 12f, 6f, 20, 2400f, "Granite Surge"));
														int p = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 30f * npc.scale, Main.rgbToHsl(new Color(183, 247, 255)).X, 0f);
														Main.projectile[p].localAI[0] = 1f;
														Main.projectile[p].localAI[1] = 0.03f;
													}
													SoundEngine.PlaySound(ref SoundID.Item92, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
												}
												else
												{
													float attackTime = npc.ai[1] % 60f;
													if (Main.netMode != 1)
													{
														if (attackTime == 40f)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0f);
														}
														else if (attackTime < 40f)
														{
															Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
														}
													}
													lightning = attackTime > 30f && attackTime < 60f;
													((Entity)npc).direction = (int)npc.ai[2];
													npc.rotation += MathHelper.SmoothStep(npc.ai[2] * 0.3f * ((float)Math.PI / 4f), 0f, attackTime / 60f);
												}
												((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * (tooFar ? 0.23f : 0.1f) * Math.Abs(Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * npc.ai[1] / 60f), default(Vector2)).X);
												if (tooFar || ((Vector2)(ref ((Entity)npc).velocity)).Length() > 10f)
												{
													((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
												}
											}
										}
									}
									else
									{
										if (npc.ai[1] == 0f)
										{
											npc.ai[2] = ((npc.ai[0] != 5f) ? ((float)(-Math.Sign(shootDir.X))) : (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f));
											npc.netUpdate = true;
										}
										else
										{
											if (npc.ai[1] <= 480f && npc.ai[1] % (float)(legendaryMode ? 25 : 30) == 0f)
											{
												if (npc.ai[0] == 5f && AnyOrbiters(((Entity)npc).whoAmI) == 0)
												{
													npc.ai[0] -= 0.5f;
													npc.ai[2] = Math.Sign(shootDir.X);
													npc.netUpdate = true;
												}
												if (Main.netMode != 1)
												{
													Vector2 spawnPos = ((Entity)npc).Center;
													shootDir = Utils.RotatedBy(Vector2.Normalize(shootDir), (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 2f, (float)Math.PI / 2f) * ((npc.ai[0] == 5f) ? 1.2f : 1f) + (float)Math.PI), default(Vector2));
													for (int l = 0; l < 1200; l++)
													{
														if (Collision.SolidCollision(spawnPos + shootDir * (float)l, 2, 2))
														{
															spawnPos += shootDir * (float)l;
															break;
														}
													}
													Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), spawnPos, Vector2.Zero, ModContent.ProjectileType<EnergizedGranite>(), GraniteDamage, 0f, Main.myPlayer, (float)(((Entity)npc).whoAmI + 1), (npc.ai[0] == 5f) ? 1f : 0f, 0f);
												}
												SoundEngine.PlaySound(ref SoundID.DD2_LightningAuraZap, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
												SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
											}
											if (npc.ai[0] == 5f)
											{
												shootDir = Vector2.Normalize(shootDir);
												if (((Entity)npc).Distance(targetPos) < 360f)
												{
													((Entity)npc).velocity = ((Entity)npc).velocity - shootDir * 0.23f;
												}
												else
												{
													((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * 0.23f;
												}
												((Entity)npc).velocity = ((Entity)npc).velocity + Utils.RotatedBy(shootDir, (double)(npc.ai[2] * ((float)Math.PI / 2f)), default(Vector2)) * 0.16f;
											}
											else
											{
												targetPos.X += 240f * npc.ai[2];
												targetPos.Y -= 420f;
												((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.0028f;
												if (((Entity)npc).Distance(targetPos) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 64f)
												{
													npc.ai[2] *= -1f;
												}
											}
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
											((Entity)npc).direction = (int)npc.ai[2];
										}
										GraniteEnergyStorm obj7 = ges;
										obj7.scalePulse += (float)((Entity)npc).direction;
										npc.rotation += 0.23561947f * (float)((Entity)npc).direction;
										if ((npc.ai[1] += 1f) > 540f)
										{
											if (npc.ai[0] == 5f && AnyOrbiters(((Entity)npc).whoAmI) == 0)
											{
												npc.ai[0] += 0.5f;
											}
											else if (Utils.NextBool(Main.rand, 2) || npc.ai[0] != 5f)
											{
												if (ges.rage >= 2700)
												{
													npc.ai[0] = 0f;
												}
												else
												{
													npc.ai[0] += 1f;
												}
											}
											else
											{
												npc.ai[0] -= 1f;
											}
											npc.ai[1] = 0f;
											npc.ai[2] = 0f;
											npc.ai[3] = 0f;
											npc.netUpdate = true;
											npc.TargetClosest(true);
										}
									}
								}
								else
								{
									if (npc.ai[1] == 0f)
									{
										if (AnyOrbiters(((Entity)npc).whoAmI, encroaching: true, coalesced: false) == 0)
										{
											npc.ai[0] += 2f;
											npc.netUpdate = true;
										}
										if (npc.localAI[0] == 0f && npc.localAI[1] == 0f)
										{
											Vector2 center3 = GetCenterOfRoom(targetPos, 1600);
											npc.localAI[0] = center3.X;
											npc.localAI[1] = center3.Y;
										}
										npc.ai[2] = 56f;
										npc.ai[3] = 104f;
										((Entity)npc).velocity = ((Entity)npc).velocity + (new Vector2(npc.localAI[0], npc.localAI[1]) - ((Entity)npc).Center) * 0.0028f;
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
										GraniteEnergyStorm obj8 = ges;
										obj8.scalePulse += (float)((Entity)npc).direction;
										npc.rotation += 0.23561947f * (float)((Entity)npc).direction;
										if (!(((Entity)npc).Distance(new Vector2(npc.localAI[0], npc.localAI[1])) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 16f))
										{
											goto IL_33d1;
										}
										npc.localAI[0] = 0f;
										npc.localAI[1] = 0f;
									}
									if (npc.ai[1] > 575f)
									{
										float lerp4 = (npc.ai[1] - 575f) / 15f;
										GraniteEnergyStorm obj9 = ges;
										obj9.scalePulse += lerp4 * (float)((Entity)npc).direction;
										npc.rotation += 0.23561947f * (float)((Entity)npc).direction * lerp4;
									}
									else if (npc.ai[1] > 540f)
									{
										GraniteEnergyStorm obj10 = ges;
										obj10.scalePulse += MathHelper.Max(0f, 1f - (npc.ai[1] - 540f) / 35f) * 0.03f * (float)((Entity)npc).direction;
										npc.rotation += (float)Math.PI / 40f * (float)((Entity)npc).direction * MathHelper.Max(0f, 1f - (npc.ai[1] - 540f) / 35f);
									}
									else if (npc.ai[1] < 60f)
									{
										GraniteEnergyStorm obj11 = ges;
										obj11.scalePulse += MathHelper.Max(0f, 1f - npc.ai[1] / 60f) * (float)((Entity)npc).direction;
										npc.rotation += 0.23561947f * (float)((Entity)npc).direction * MathHelper.Max(0f, 1f - npc.ai[1] / 60f);
									}
									else
									{
										GraniteEnergyStorm obj12 = ges;
										obj12.scalePulse += MathHelper.Min(1f, (npc.ai[1] - 60f) / 60f) * 0.03f * (float)((Entity)npc).direction;
										npc.rotation += (float)Math.PI / 40f * (float)((Entity)npc).direction * MathHelper.Min(1f, (npc.ai[1] - 60f) / 60f);
									}
									if (npc.ai[1] > 45f && npc.ai[1] < 75f)
									{
										npc.ai[2] = MathHelper.SmoothStep(56f, 800f, (npc.ai[1] - 45f) / 30f);
									}
									else if (npc.ai[1] > 545f && npc.ai[1] < 575f)
									{
										float lerp5 = (npc.ai[1] - 545f) / 30f;
										npc.ai[2] = MathHelper.SmoothStep(800f, 56f, lerp5);
										npc.ai[3] = MathHelper.Lerp(npc.ai[3], 104f, lerp5 * lerp5 * lerp5);
									}
									else if (npc.ai[1] > 75f && npc.ai[1] < 545f)
									{
										if ((npc.ai[1] - 75f) % 60f == 0f)
										{
											if (AnyOrbiters(((Entity)npc).whoAmI, encroaching: true, coalesced: false) == 0)
											{
												npc.ai[0] += 2f;
												npc.netUpdate = true;
											}
											else if (Main.netMode != 1)
											{
												for (int m = 2; m < 5 - AnyOrbiters(((Entity)npc).whoAmI, encroaching: false); m++)
												{
													int s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y, ModContent.NPCType<EnergyConduit>(), 0, (float)(((Entity)npc).whoAmI + 1), 0f, 0f, 0f, 255);
													((Entity)Main.npc[s2]).velocity = Utils.NextVector2CircularEdge(Main.rand, (float)m, (float)m) * 5f;
													if (Main.netMode == 2 && s2 < 200)
													{
														NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
													}
												}
											}
										}
										float length2 = ((Vector2)(ref shootDir)).Length();
										npc.ai[3] += Math.Sign(length2 - npc.ai[3]);
										if (length2 > 720f)
										{
											((Entity)npc).velocity = ((Entity)npc).velocity + shootDir / length2 * (length2 - 720f) * 0.0038f;
										}
									}
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
									if ((npc.ai[1] += 1f) > 600f)
									{
										if (Utils.NextBool(Main.rand, 2))
										{
											npc.ai[0] += 1f;
										}
										else
										{
											npc.ai[0] -= 1f;
										}
										npc.ai[1] = 0f;
										npc.ai[2] = 0f;
										npc.ai[3] = 0f;
										npc.netUpdate = true;
										npc.TargetClosest(true);
									}
								}
							}
							else
							{
								shootDir = Vector2.Normalize(shootDir);
								if (Main.netMode != 1)
								{
									if (npc.ai[1] < 25f)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
									}
									else if (npc.ai[1] == 25f)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0f);
									}
								}
								if (npc.ai[1] < 15f)
								{
									npc.rotation += MathHelper.Lerp(0.3f, 0.1f, npc.ai[1] / 15f) * ((float)Math.PI / 4f) * (float)((Entity)npc).direction;
									((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * 0.3f;
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.96f;
								}
								else if (npc.ai[1] < 45f)
								{
									npc.rotation += MathHelper.Lerp(0.1f, 0.8f, (npc.ai[1] - 15f) / 30f) * ((float)Math.PI / 4f) * (float)((Entity)npc).direction;
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
								}
								else if (npc.ai[1] == 45f)
								{
									npc.rotation += (float)Math.PI / 5f * (float)((Entity)npc).direction;
									((Entity)npc).velocity = shootDir * 22f;
									((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X);
									SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
								}
								else if (npc.ai[1] < 65f)
								{
									npc.rotation += (float)Math.PI / 5f * (float)((Entity)npc).direction;
								}
								else
								{
									npc.rotation += MathHelper.Lerp(0.8f, 0.3f, (npc.ai[1] - 65f) / 35f) * ((float)Math.PI / 4f) * (float)((Entity)npc).direction;
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.96f;
								}
								if ((npc.ai[1] += 1f) > 90f)
								{
									if ((npc.ai[2] += 1f) > 2f)
									{
										if (ges.rage >= 2700)
										{
											npc.ai[0] = 0f;
										}
										else
										{
											npc.ai[0] += 1f;
										}
										npc.ai[2] = 0f;
									}
									npc.ai[1] = 0f;
									npc.netUpdate = true;
									npc.TargetClosest(true);
								}
							}
						}
						else if (npc.ai[1] == 0f && ges.generate < (masterMode ? 3 : 2) && AnyOrbiters(((Entity)npc).whoAmI) == 0)
						{
							npc.ai[0] += 0.5f;
							ges.generate = 0;
							npc.netUpdate = true;
						}
						else
						{
							GraniteEnergyStorm obj13 = ges;
							obj13.scalePulse += (float)((Entity)npc).direction;
							npc.rotation += 0.23561947f * (float)((Entity)npc).direction;
							if (npc.ai[1] > 30f)
							{
								GraniteEnergyStorm obj14 = ges;
								obj14.generate--;
								if (masterMode)
								{
									GraniteEnergyStorm obj15 = ges;
									obj15.generate--;
								}
								if ((npc.ai[1] += 1f) >= (masterMode ? 60f : 90f))
								{
									npc.ai[1] = 0f;
									npc.ai[2] += 1f;
								}
								((Entity)npc).velocity = ((Entity)npc).velocity * 0.96f;
							}
							else if (ges.generate < 60)
							{
								if (Main.netMode != 1)
								{
									if (ges.generate < 40)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
									}
									else if (ges.generate == 40)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0.5f);
									}
								}
								if (ges.generate < 45)
								{
									((Entity)npc).velocity = ((Entity)npc).velocity + shootDir * (0.0012f * (float)Math.Sin((float)ges.generate / 45f * (float)Math.PI) + 0.0006f);
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
								}
								else
								{
									((Entity)npc).velocity = Vector2.Normalize(shootDir) * 0.01f;
								}
								if (ges.generate == 0)
								{
									SoundEngine.PlaySound(ref SoundID.NPCDeath43, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
								}
								if (masterMode)
								{
									GraniteEnergyStorm obj16 = ges;
									obj16.generate++;
								}
								GraniteEnergyStorm obj17 = ges;
								if (++obj17.generate >= 60)
								{
									((Entity)npc).velocity = ((Entity)npc).velocity * (MathHelper.Clamp(((Vector2)(ref shootDir)).Length(), 400f, 1200f) * 3f);
									SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
								}
							}
							else
							{
								npc.ai[1] += 1f;
							}
							if (npc.ai[2] > 2f)
							{
								npc.ai[0] += 1f;
								if (AnyOrbiters(((Entity)npc).whoAmI) == 0)
								{
									npc.ai[0] += 0.5f;
								}
								else if (Utils.NextBool(Main.rand, 2))
								{
									npc.ai[0] += 2f;
								}
								npc.ai[1] = 0f;
								npc.ai[2] = 0f;
								ges.generate = 0;
								npc.netUpdate = true;
								npc.TargetClosest(true);
							}
						}
					}
					else
					{
						GraniteEnergyStorm obj18 = ges;
						obj18.scalePulse += npc.ai[1] / 60f * (float)((Entity)npc).direction;
						npc.rotation += 0.23561947f * (float)((Entity)npc).direction;
						if (npc.ai[1] == 0f)
						{
							SoundEngine.PlaySound(ref SoundID.NPCDeath43, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
							if (Main.netMode != 1)
							{
								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 2f, 0.5f);
							}
						}
						if ((npc.ai[1] += 1f) > 60f)
						{
							npc.ai[0] += 1f;
							npc.ai[1] = 0f;
							npc.netUpdate = true;
							npc.TargetClosest(true);
						}
					}
				}
				else
				{
					if (npc.ai[1] == 0f)
					{
						npc.ai[2] = npc.rotation;
						npc.netUpdate = true;
					}
					npc.rotation += npc.ai[1] / 600f * ((float)Math.PI / 4f);
					if (npc.ai[1] <= 120f && npc.ai[1] % 20f == 0f)
					{
						SoundEngine.PlaySound(ref SoundID.DD2_LightningAuraZap, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					}
					if (Main.netMode != 1)
					{
						if (npc.ai[1] < 160f)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
						}
						if (npc.ai[1] < 180f && npc.ai[1] % 20f == 0f)
						{
							Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteEnergyStormEffects>(), 0, 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 1f, 0f);
						}
					}
					if (Main.netMode != 1)
					{
						if (npc.ai[1] == 15f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation = npc.ai[2];
							shootDir = Utils.ToRotationVector2(rotation);
							for (int n = 0; n < 1200; n++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)n, 2, 2))
								{
									targetPos += shootDir * (float)n;
									break;
								}
							}
							int s3 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<EncroachingEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation, -1f, 0f, 255);
							if (Main.netMode == 2 && s3 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s3, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 30f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation2 = npc.ai[2] + (float)Math.PI;
							shootDir = Utils.ToRotationVector2(rotation2);
							for (int num6 = 0; num6 < 1200; num6++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num6, 2, 2))
								{
									targetPos += shootDir * (float)num6;
									break;
								}
							}
							int s4 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation2, -1f, 0f, 255);
							if (Main.netMode == 2 && s4 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s4, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 45f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation3 = npc.ai[2] + MathHelper.ToRadians(120f);
							shootDir = Utils.ToRotationVector2(rotation3);
							for (int num7 = 0; num7 < 1200; num7++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num7, 2, 2))
								{
									targetPos += shootDir * (float)num7;
									break;
								}
							}
							int s5 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<EncroachingEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation3, -1f, 0f, 255);
							if (Main.netMode == 2 && s5 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s5, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 60f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation4 = npc.ai[2] + (float)Math.PI + MathHelper.ToRadians(72f);
							shootDir = Utils.ToRotationVector2(rotation4);
							for (int num8 = 0; num8 < 1200; num8++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num8, 2, 2))
								{
									targetPos += shootDir * (float)num8;
									break;
								}
							}
							int s6 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation4, -1f, 0f, 255);
							if (Main.netMode == 2 && s6 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s6, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 75f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation5 = npc.ai[2] - MathHelper.ToRadians(120f);
							shootDir = Utils.ToRotationVector2(rotation5);
							for (int num9 = 0; num9 < 1200; num9++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num9, 2, 2))
								{
									targetPos += shootDir * (float)num9;
									break;
								}
							}
							int s7 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<EncroachingEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation5, -1f, 0f, 255);
							if (Main.netMode == 2 && s7 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s7, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 90f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation6 = npc.ai[2] + (float)Math.PI + MathHelper.ToRadians(144f);
							shootDir = Utils.ToRotationVector2(rotation6);
							for (int num10 = 0; num10 < 1200; num10++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num10, 2, 2))
								{
									targetPos += shootDir * (float)num10;
									break;
								}
							}
							int s8 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation6, -1f, 0f, 255);
							if (Main.netMode == 2 && s8 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s8, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 105f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation7 = npc.ai[2] + (float)Math.PI - MathHelper.ToRadians(144f);
							shootDir = Utils.ToRotationVector2(rotation7);
							for (int num11 = 0; num11 < 1200; num11++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num11, 2, 2))
								{
									targetPos += shootDir * (float)num11;
									break;
								}
							}
							int s9 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation7, -1f, 0f, 255);
							if (Main.netMode == 2 && s9 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s9, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (npc.ai[1] == 120f)
						{
							targetPos = ((Entity)npc).Center - Vector2.One;
							float rotation8 = npc.ai[2] + (float)Math.PI - MathHelper.ToRadians(72f);
							shootDir = Utils.ToRotationVector2(rotation8);
							for (int num12 = 0; num12 < 1200; num12++)
							{
								if (Collision.SolidCollision(targetPos + shootDir * (float)num12, 2, 2))
								{
									targetPos += shootDir * (float)num12;
									break;
								}
							}
							int s10 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)targetPos.X, (int)targetPos.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)(((Entity)npc).whoAmI + 1), rotation8, -1f, 0f, 255);
							if (Main.netMode == 2 && s10 < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s10, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
					if ((npc.ai[1] += 1f) > 180f)
					{
						lastHitEnergyStormShield = true;
						npc.ai[0] += 1f;
						npc.ai[1] = 0f;
						npc.ai[2] = 0f;
						npc.netUpdate = true;
						npc.TargetClosest(true);
					}
				}
			}
			else
			{
				ges.scalePulse = 0f;
				if (npc.ai[1] != 0f && npc.ai[2] != 0f)
				{
					((Vector2)(ref targetPos))._002Ector(npc.ai[1], npc.ai[2]);
				}
				if (npc.ai[1] == 0f && npc.ai[2] == 0f)
				{
					targetPos = GetCenterOfRoom(targetPos, 2400);
					npc.ai[1] = targetPos.X;
					npc.ai[2] = targetPos.Y;
				}
				else if (((Entity)npc).Distance(targetPos) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 16f)
				{
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					npc.ai[2] = 0f;
					npc.netUpdate = true;
					npc.TargetClosest(true);
				}
				else
				{
					((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * 0.0038f;
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
					npc.rotation += ((Vector2)(ref ((Entity)npc).velocity)).Length() * (float)((Entity)npc).direction / 16f;
				}
			}
			goto IL_33d1;
		}
		if (npc.ModNPC is CoalescedEnergy)
		{
			NPC storm = Main.npc[(int)npc.ai[0] - 1];
			if (!((Entity)storm).active)
			{
				((Entity)npc).active = false;
				npc.netUpdate = true;
				return false;
			}
			ModNPC modNPC2 = storm.ModNPC;
			ges = (GraniteEnergyStorm)(object)((modNPC2 is GraniteEnergyStorm) ? modNPC2 : null);
			float offset = npc.ai[1] + ges.scalePulse * ((float)Math.PI / 4f) * 0.2f;
			if (ges.generate > 0)
			{
				offset -= Utils.ToRotation(((Entity)storm).velocity);
			}
			Vector2 hoverPos = Utils.ToRotationVector2(offset) * storm.scale;
			float num5 = storm.ai[0];
			hoverPos = ((num5 == 4f || num5 == 6f) ? (hoverPos * ((storm.ai[3] == 0f) ? 104f : storm.ai[3])) : (hoverPos * 104f));
			if (ges.generate > 0)
			{
				hoverPos = Utils.RotatedBy(hoverPos * new Vector2(1f + (float)ges.generate / 600f, 1f - (float)ges.generate / 150f), (double)Utils.ToRotation(((Entity)storm).velocity), default(Vector2));
			}
			hoverPos += ((Entity)storm).Center;
			if (npc.ai[2] == -1f)
			{
				if (npc.localAI[0] < 1f)
				{
					npc.localAI[0] += 0.2f;
				}
				((Entity)npc).velocity = ((Entity)npc).velocity + (hoverPos - ((Entity)npc).Center) * 0.0048f;
				((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
				if (((Entity)npc).Distance(hoverPos) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 4f)
				{
					npc.ai[2] += 1f;
				}
			}
			else
			{
				if (npc.localAI[0] > 0f)
				{
					npc.localAI[0] -= 0.05f;
				}
				((Entity)npc).Center = hoverPos;
				((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
			}
			npc.dontTakeDamage = storm.ai[0] < 2f;
		}
		else if (npc.ModNPC is EncroachingEnergy)
		{
			if (npc.ai[0] == 0f)
			{
				((Entity)npc).active = false;
				npc.netUpdate = true;
				return false;
			}
			NPC storm2 = Main.npc[(int)npc.ai[0] - 1];
			if (!((Entity)storm2).active)
			{
				((Entity)npc).active = false;
				npc.netUpdate = true;
				return false;
			}
			ModNPC modNPC3 = storm2.ModNPC;
			ges = (GraniteEnergyStorm)(object)((modNPC3 is GraniteEnergyStorm) ? modNPC3 : null);
			Vector2 hoverPos2 = Utils.ToRotationVector2(npc.ai[1] - ges.scalePulse * ((float)Math.PI / 4f) * 0.3f) * storm2.scale;
			bool lightning2 = false;
			float num5 = storm2.ai[0];
			if (num5 != 4f)
			{
				if (num5 != 6f)
				{
					hoverPos2 *= 56f;
				}
				else
				{
					hoverPos2 *= 56f;
					lightning2 = storm2.ai[1] > 0f;
				}
			}
			else
			{
				lightning2 = storm2.ai[1] > 0f;
				if (lightning2)
				{
					if (storm2.ai[1] % 3f == 0f)
					{
						SoundEngine.PlaySound(ref SoundID.DD2_LightningAuraZap, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
					}
					float point = 0f;
					if (Main.netMode != 1)
					{
						Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
						while (enumerator.MoveNext())
						{
							Player player = enumerator.Current;
							if (!player.immune && Collision.CheckAABBvLineCollision(((Entity)player).position, ((Entity)player).Size, ((Entity)npc).Center, ((Entity)storm2).Center, npc.scale * 16f, ref point))
							{
								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<GraniteBurst>(), ConduitDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
					}
				}
				hoverPos2 *= ((storm2.ai[2] == 0f) ? 56f : storm2.ai[2]);
			}
			hoverPos2 += ((Entity)storm2).Center;
			npc.rotation += (float)((Entity)storm2).direction * 0.1f;
			if (npc.ai[2] == -1f)
			{
				lightning2 = true;
				((Entity)npc).velocity = ((Entity)npc).velocity + (hoverPos2 - ((Entity)npc).Center) * 0.0048f;
				((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
				if (((Entity)npc).Distance(hoverPos2) < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 4f)
				{
					npc.ai[2] += 1f;
				}
			}
			else
			{
				((Entity)npc).Center = hoverPos2;
				((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
			}
			if (lightning2)
			{
				if (npc.localAI[0] < 1f)
				{
					npc.localAI[0] += ((npc.ai[2] == -1f) ? 0.2f : 0.05f);
				}
			}
			else if (npc.localAI[0] > 0f)
			{
				npc.localAI[0] -= ((npc.ai[2] == -1f) ? 0.05f : 0.2f);
			}
			npc.dontTakeDamage = storm2.ai[0] < 2f;
		}
		else if (npc.ModNPC is EnergyConduit)
		{
			if (npc.ai[1] < 0f)
			{
				NPC storm3 = Main.npc[(int)npc.ai[0] - 1];
				Rectangle hitbox = ((Entity)storm3).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)npc).Hitbox))
				{
					storm3.SimpleStrikeNPC(npc.lifeMax - npc.life, Math.Sign(((Entity)npc).velocity.X), false, 0f, (DamageClass)null, false, 0f, false);
					npc.StrikeInstantKill();
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteBurst>(), ConduitDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, Vector2.UnitX, 12f, 6f, 20, 2400f, "Granite Screenshake"));
					SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
				}
				else
				{
					((Entity)npc).velocity = Vector2.Normalize(((Entity)storm3).Center - ((Entity)npc).Center) * 16f;
				}
				npc.dontTakeDamage = true;
				if (npc.ai[1] > -60f)
				{
					npc.ai[1] = -60f;
				}
			}
			else
			{
				((Entity)npc).velocity = ((Entity)npc).velocity * 0.98f;
			}
			if ((npc.ai[1] += 1f) > 120f)
			{
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<GraniteBurst>(), ConduitDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.StrikeInstantKill();
				Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, Vector2.UnitX, 12f, 6f, 20, 2400f, "Granite Screenshake"));
				SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
			}
			npc.rotation += ((Entity)npc).velocity.X / 15f;
			if (npc.alpha > 0)
			{
				npc.alpha -= 17;
			}
		}
		goto IL_3cc4;
		IL_33d1:
		if (lightning && npc.localAI[3] < 1f)
		{
			npc.localAI[3] += 0.1f;
		}
		else if (!lightning && npc.localAI[3] > 0f)
		{
			npc.localAI[3] -= 0.1f;
		}
		if (npc.ai[0] % 1f == 0f)
		{
			ges.rage = 0;
		}
		else if (ges.rage < 2700)
		{
			GraniteEnergyStorm obj19 = ges;
			obj19.rage++;
		}
		npc.dontTakeDamage = npc.ai[0] < 2f || npc.ai[0] >= 7f;
		goto IL_3cc4;
		IL_3cc4:
		return false;
	}

	public override bool PreKill(NPC npc)
	{
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).PreKill(npc);
		}
		if (npc.ModNPC is GraniteEnergyStorm && npc.ai[0] < 7f)
		{
			return false;
		}
		return true;
	}

	public override bool CheckDead(NPC npc)
	{
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).CheckDead(npc);
		}
		if (npc.ModNPC is GraniteEnergyStorm && npc.ai[0] < 7f)
		{
			npc.ai[0] = 7f;
			npc.ai[1] = 0f;
			npc.ai[2] = 0f;
			npc.ai[3] = 0f;
			npc.life = 1;
			npc.dontTakeDamage = true;
			npc.netUpdate = true;
			return false;
		}
		return true;
	}

	public override void HitEffect(NPC npc, HitInfo hit)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		if (!(npc.ModNPC is EnergyConduit))
		{
			lastHitEnergyStormShield = (npc.ModNPC is CoalescedEnergy || npc.ModNPC is EncroachingEnergy) && !(npc.ModNPC is GraniteEnergyStorm);
		}
		if (!(npc.ModNPC is GraniteEnergyStorm) || npc.life > 0 || !(npc.ai[0] < 7f))
		{
			return;
		}
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC orbiters = enumerator.Current;
			if (orbiters.ai[0] == (float)(((Entity)npc).whoAmI + 1) && (orbiters.ModNPC is EncroachingEnergy || orbiters.ModNPC is CoalescedEnergy))
			{
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)orbiters).GetSource_FromAI((string)null), ((Entity)orbiters).Center, Vector2.Zero, (orbiters.ModNPC is CoalescedEnergy) ? ModContent.ProjectileType<GraniteBurst>() : ModContent.ProjectileType<EnergyBurst>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				orbiters.StrikeInstantKill();
			}
		}
		npc.ai[0] = 7f;
		npc.ai[1] = 0f;
		npc.ai[2] = 0f;
		npc.ai[3] = 0f;
		npc.life = 1;
		npc.dontTakeDamage = true;
		npc.netUpdate = true;
	}

	public override void OnHitPlayer(NPC npc, Player target, HurtInfo hurtInfo)
	{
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
		if (((uint)num & (b ? 1u : 0u)) == 0 || (!(npc.ModNPC is GraniteEnergyStorm) && !(npc.ModNPC is CoalescedEnergy) && !(npc.ModNPC is EncroachingEnergy)))
		{
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) == "FallenBeholder"))
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (!(((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "FallenBeholder2"))
			{
				return;
			}
		}
		ModBuff debuff = default(ModBuff);
		if (FargoSouls.TryFind<ModBuff>("SmiteBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 240, true, false);
		}
		target.AddBuff(144, 60, true, false);
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, HitInfo hit, int damageDone)
	{
		if (!ThoriumRework.Disabled && npc.ModNPC is EnergyConduit)
		{
			if (npc.ai[1] > 75f && npc.ai[1] < 105f)
			{
				npc.ai[1] = -60f - npc.ai[1] - 60f;
				npc.dontTakeDamage = true;
				npc.netUpdate = true;
			}
			else if (npc.ai[1] < 60f)
			{
				npc.ai[1] = 60f;
				npc.dontTakeDamage = true;
				npc.netUpdate = true;
			}
		}
	}

	public override void OnHitByProjectile(NPC npc, Projectile projectile, HitInfo hit, int damageDone)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled || !(npc.ModNPC is EnergyConduit) || !(projectile.ModProjectile is GraniteCharge))
		{
			return;
		}
		if (Main.netMode != 1)
		{
			Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<EnergyBurst>(), projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
			if (npc.ai[0] > 0f)
			{
				for (int i = 0; i < 3; i++)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.NextVector2CircularEdge(Main.rand, 8f, 8f), ModContent.ProjectileType<EnergySpike>(), projectile.damage, 0f, Main.myPlayer, (float)Main.npc[(int)npc.ai[0] - 1].target, 2f, 0f);
				}
			}
		}
		projectile.Kill();
	}

	public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is EnergyConduit) || !(projectile.ModProjectile is GraniteCharge))
		{
			return null;
		}
		return true;
	}

	public override bool? CanFallThroughPlatforms(NPC npc)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is EnergyConduit))
		{
			return null;
		}
		return true;
	}

	public override bool PreDraw(NPC npc, SpriteBatch sprite, Vector2 screenPosition, Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return ((GlobalNPC)this).PreDraw(npc, sprite, screenPosition, lightColor);
		}
		_ = ((Entity)npc).Center - screenPosition;
		if (npc.ModNPC is GraniteEnergyStorm && npc.localAI[3] > 0f)
		{
			Texture2D texture = ModContent.Request<Texture2D>("ThoriumRework/NPCs/GraniteEnergyStormEffect", (AssetRequestMode)2).Value;
			int textureHeight = texture.Height / Main.projFrames[443];
			float scale = npc.scale * npc.localAI[3];
			sprite.Draw(texture, ((Entity)npc).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, textureHeight * (int)(npc.frameCounter / 2.0), texture.Width, textureHeight), Color.White * scale, npc.rotation, new Vector2((float)texture.Width, (float)textureHeight) * 0.5f, scale * 0.8f + (float)Math.Sin(npc.rotation * 4f) * 0.2f, (SpriteEffects)0, 0f);
			sprite.Draw(texture, ((Entity)npc).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, textureHeight * (int)(npc.frameCounter / 2.0), texture.Width, textureHeight), Color.White * scale, 0f - npc.rotation, new Vector2((float)texture.Width, (float)textureHeight) * 0.5f, scale * 0.6f - (float)Math.Sin(npc.rotation * 4f) * 0.2f, (SpriteEffects)0, 0f);
		}
		else if (npc.ai[0] > 0f && (npc.ModNPC is EncroachingEnergy || npc.ModNPC is CoalescedEnergy) && npc.localAI[0] > 0f)
		{
			Vector2 startPos = ((Entity)Main.npc[(int)npc.ai[0] - 1]).Center;
			Vector2 endPos = ((Entity)npc).Center;
			Texture2D texture2 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergySurge", (AssetRequestMode)2).Value;
			float scale2 = Vector2.Distance(startPos, endPos);
			scale2 = ((scale2 < 96f) ? (scale2 / 8f) : ((scale2 < 132f) ? (scale2 / 16f) : ((!(scale2 < 240f)) ? (scale2 / 32f) : (scale2 / 24f))));
			int arcCount = (int)scale2;
			scale2 = npc.scale * npc.localAI[0];
			List<Vector2> arcPoints = new List<Vector2>();
			for (int i = 1; i < arcCount; i++)
			{
				arcPoints.Add(Vector2.SmoothStep(startPos, endPos, (float)i / (float)arcCount) + ((i > 1) ? (scale2 * 15f) : 0f) * Utils.NextVector2Circular(Main.rand, (float)texture2.Width, (float)texture2.Height) / 5f);
			}
			lightColor = Color.White;
			for (int j = 0; j < arcPoints.Count; j++)
			{
				if (j > 0)
				{
					startPos = arcPoints[j - 1];
				}
				sprite.Draw(texture2, startPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture2) / 2f, scale2, (SpriteEffects)0, 0f);
			}
			sprite.Draw(texture2, endPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture2) / 2f, scale2, (SpriteEffects)0, 0f);
			startPos = ((Entity)Main.npc[(int)npc.ai[0] - 1]).Center;
			for (int k = 0; k < arcPoints.Count; k++)
			{
				if (k > 0)
				{
					startPos = arcPoints[k - 1];
				}
				endPos = ((k >= arcPoints.Count - 1) ? ((Entity)npc).Center : arcPoints[k]);
				sprite.Draw(texture2, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture2.Height / 2 - 1, texture2.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture2.Width / 2f, 0f), new Vector2(scale2, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		Vector2 center = ((Entity)npc).Center - screenPosition;
		if (npc.ModNPC is EnergyConduit && npc.ai[1] > 60f)
		{
			center.X -= 2f;
			center.Y += 2f;
			Texture2D texture = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value;
			float colorFade = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (Math.Abs(npc.ai[1]) - 60f) / 60f), default(Vector2)).Y;
			sprite.Draw(texture, center, (Rectangle?)null, new Color(183, 247, 255, 0) * colorFade, npc.rotation, Utils.Size(texture) * 0.5f, npc.scale * 4f * colorFade, (SpriteEffects)0, 0f);
			sprite.Draw(texture, center, (Rectangle?)null, new Color(200, 200, 200, 0) * colorFade, npc.rotation, Utils.Size(texture) * 0.5f, npc.scale * 2f * colorFade, (SpriteEffects)0, 0f);
			if (!(npc.ai[1] < 75f) && !(npc.ai[1] > 105f))
			{
				center.X += 2f;
				center.Y -= 2f;
				texture = ModContent.Request<Texture2D>("ThoriumMod/Textures/Sword_Indicator", (AssetRequestMode)2).Value;
				sprite.Draw(texture, center - Vector2.UnitY * (float)((Entity)npc).height, (Rectangle?)null, Color.White, 0f, Utils.Size(texture) * 0.5f, 1f, (SpriteEffects)0, 0f);
			}
		}
	}

	public override Color? GetAlpha(NPC npc, Color drawColor)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!(npc.ModNPC is EncroachingEnergy))
		{
			ModNPC modNPC = npc.ModNPC;
			return ((modNPC != null) ? modNPC.GetAlpha(drawColor) : ((Color?)null)) ?? ((GlobalNPC)this).GetAlpha(npc, drawColor);
		}
		return Color.White;
	}

	private static Vector2 GetCenterOfRoom(Vector2 start, int maxDistance, int attempts = 1000)
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		float xL = 0f;
		float yL = 0f;
		float xR = 0f;
		float yR = 0f;
		for (int i = 0; i < maxDistance; i++)
		{
			if ((xL == 0f && Collision.SolidCollision(start - Vector2.UnitX * (float)i, 1, 1)) || i == maxDistance - 1)
			{
				xL = start.X - (float)i;
			}
			if ((xR == 0f && Collision.SolidCollision(start + Vector2.UnitX * (float)i, 1, 1)) || i == maxDistance - 1)
			{
				xR = start.X + (float)i;
			}
			if ((yL == 0f && Collision.SolidCollision(start - Vector2.UnitY * (float)i, 1, 1)) || i == maxDistance - 1)
			{
				yL = start.Y - (float)i;
			}
			if ((yR == 0f && Collision.SolidCollision(start + Vector2.UnitY * (float)i, 1, 1)) || i == maxDistance - 1)
			{
				yR = start.Y + (float)i;
			}
			if (xL > 0f && xR > 0f && yL > 0f && yR > 0f)
			{
				break;
			}
		}
		Vector2 final = new Vector2(xL + xR, yL + yR) * 0.5f;
		if (--attempts < 1)
		{
			return final;
		}
		if (final == start)
		{
			return start;
		}
		return GetCenterOfRoom(final, maxDistance, attempts);
	}

	private static int AnyOrbiters(int whoAmI, bool encroaching = true, bool coalesced = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		int orbiterCount = 0;
		if (encroaching || coalesced)
		{
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.ai[0] == (float)(whoAmI + 1) && ((encroaching && npc.ModNPC is EncroachingEnergy) || (coalesced && npc.ModNPC is CoalescedEnergy)))
				{
					orbiterCount++;
				}
			}
		}
		return orbiterCount;
	}
}
