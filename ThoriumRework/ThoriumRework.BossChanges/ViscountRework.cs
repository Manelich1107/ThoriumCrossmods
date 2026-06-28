using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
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
using Terraria.ModLoader.IO;
using ThoriumMod.Buffs;
using ThoriumMod.NPCs.BossViscount;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;
using ThoriumMod.WorldGeneration;
using ThoriumRework.Projectiles;

namespace ThoriumRework.BossChanges;

public class ViscountRework : GlobalNPC
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static hook_NPCLoot_DropCommonLifeAndMana _003C_003E9__4_0;

		internal void _003CLoad_003Eb__4_0(orig_NPCLoot_DropCommonLifeAndMana orig, NPC self, Player closestPlayer)
		{
			if (!(self.ModNPC is BiteyBaby) || !Main.expertMode)
			{
				orig.Invoke(self, closestPlayer);
			}
		}
	}

	public static int RippleDamage = 14;

	public static int StompDamage = 16;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().bat;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!(npc.ModNPC is Viscount))
		{
			return npc.ModNPC is BiteyBaby;
		}
		return true;
	}

	public override void Load()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__4_0;
		if (obj == null)
		{
			hook_NPCLoot_DropCommonLifeAndMana val = delegate(orig_NPCLoot_DropCommonLifeAndMana orig, NPC self, Player closestPlayer)
			{
				if (!(self.ModNPC is BiteyBaby) || !Main.expertMode)
				{
					orig.Invoke(self, closestPlayer);
				}
			};
			_003C_003Ec._003C_003E9__4_0 = val;
			obj = (object)val;
		}
		On_NPC.NPCLoot_DropCommonLifeAndMana += (hook_NPCLoot_DropCommonLifeAndMana)obj;
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		if (npc.ModNPC is BiteyBaby)
		{
			npc.alpha = 255;
			return;
		}
		RippleDamage = 14;
		StompDamage = 16;
		Mod Calamity = default(Mod);
		if (npc.ModNPC is Viscount && ModLoader.TryGetMod("CalamityMod", ref Calamity))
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
				RippleDamage *= 3;
				StompDamage *= 3;
				return;
			}
		}
		if (npc.ModNPC is Viscount && Main.netMode != 1 && WorldGenerationSystem.HasAltar)
		{
			((Entity)npc).Center = WorldGenerationSystem.AltarPosition;
			((Entity)npc).position.Y -= (float)((Entity)npc).width * 0.5f;
			npc.netUpdate = true;
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_27b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_27be: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2800: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2813: Unknown result type (might be due to invalid IL or missing references)
		//IL_281d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2822: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2900: Unknown result type (might be due to invalid IL or missing references)
		//IL_2905: Unknown result type (might be due to invalid IL or missing references)
		//IL_290a: Unknown result type (might be due to invalid IL or missing references)
		//IL_290f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_2930: Unknown result type (might be due to invalid IL or missing references)
		//IL_293c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2982: Unknown result type (might be due to invalid IL or missing references)
		//IL_2993: Unknown result type (might be due to invalid IL or missing references)
		//IL_299d: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_29ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14db: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1501: Unknown result type (might be due to invalid IL or missing references)
		//IL_151e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1523: Unknown result type (might be due to invalid IL or missing references)
		//IL_1528: Unknown result type (might be due to invalid IL or missing references)
		//IL_152f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1539: Unknown result type (might be due to invalid IL or missing references)
		//IL_153e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1024: Unknown result type (might be due to invalid IL or missing references)
		//IL_1029: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Unknown result type (might be due to invalid IL or missing references)
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1081: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_178a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_185c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1866: Unknown result type (might be due to invalid IL or missing references)
		//IL_186b: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_180b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1810: Unknown result type (might be due to invalid IL or missing references)
		//IL_1815: Unknown result type (might be due to invalid IL or missing references)
		//IL_181c: Unknown result type (might be due to invalid IL or missing references)
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1843: Unknown result type (might be due to invalid IL or missing references)
		//IL_1849: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1708: Unknown result type (might be due to invalid IL or missing references)
		//IL_1569: Unknown result type (might be due to invalid IL or missing references)
		//IL_157d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1587: Unknown result type (might be due to invalid IL or missing references)
		//IL_158c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1591: Unknown result type (might be due to invalid IL or missing references)
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1632: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_207e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2088: Unknown result type (might be due to invalid IL or missing references)
		//IL_208d: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_118f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2264: Unknown result type (might be due to invalid IL or missing references)
		//IL_226e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2273: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_149e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_246c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2476: Unknown result type (might be due to invalid IL or missing references)
		//IL_247b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fd: Expected O, but got Unknown
		//IL_190e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1922: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_128c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1296: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_120d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Unknown result type (might be due to invalid IL or missing references)
		//IL_1248: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Unknown result type (might be due to invalid IL or missing references)
		//IL_135d: Unknown result type (might be due to invalid IL or missing references)
		//IL_135f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1367: Unknown result type (might be due to invalid IL or missing references)
		//IL_136c: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_196b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1976: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_2107: Unknown result type (might be due to invalid IL or missing references)
		//IL_211f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2124: Unknown result type (might be due to invalid IL or missing references)
		//IL_2129: Unknown result type (might be due to invalid IL or missing references)
		//IL_2132: Unknown result type (might be due to invalid IL or missing references)
		//IL_213a: Unknown result type (might be due to invalid IL or missing references)
		//IL_218a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2502: Unknown result type (might be due to invalid IL or missing references)
		//IL_250b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2513: Unknown result type (might be due to invalid IL or missing references)
		//IL_2563: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2304: Unknown result type (might be due to invalid IL or missing references)
		//IL_2309: Unknown result type (might be due to invalid IL or missing references)
		//IL_2312: Unknown result type (might be due to invalid IL or missing references)
		//IL_231a: Unknown result type (might be due to invalid IL or missing references)
		//IL_236a: Unknown result type (might be due to invalid IL or missing references)
		//IL_200e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2019: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4c: Unknown result type (might be due to invalid IL or missing references)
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
		Viscount v = (Viscount)(object)((modNPC is Viscount) ? modNPC : null);
		bool invis;
		Vector2 val3;
		if (v != null)
		{
			if (npc.alpha == 0 && v.counter == 4 && v.counting == 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item32, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
			}
			float despawnDistanceMultiplier = ModContent.GetInstance<CompatConfig>().speedScale;
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || (!bossRush && ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier))
			{
				npc.TargetClosest(true);
				if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active || (!bossRush && ((Entity)Main.player[npc.target]).Distance(((Entity)npc).Center) > 3000f * despawnDistanceMultiplier))
				{
					if (Main.netMode != 1)
					{
						for (int i = 0; i < 20; i++)
						{
							Vector2 spawnPos = ((Entity)npc).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * (float)Main.rand.Next(20, 80);
							int s = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos.X, (int)spawnPos.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
							Main.npc[s].ai[0] = 0f;
							Main.npc[s].ai[1] = 120f;
							((Entity)Main.npc[s]).velocity = Vector2.Normalize(spawnPos - ((Entity)npc).Center) * 6f;
							if (Main.netMode == 2 && s < 200)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, s, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
					((Entity)npc).active = false;
					npc.netUpdate = true;
					return false;
				}
			}
			invis = false;
			Vector2 bloodAltar = WorldGenerationSystem.AltarPosition;
			if (bossRush || !WorldGenerationSystem.HasAltar)
			{
				bloodAltar = ((Entity)Main.player[npc.target]).Top;
				bossRush = true;
			}
			bloodAltar.Y -= (float)((Entity)npc).width * 0.5f;
			if (((Entity)npc).Distance(bloodAltar) > 1600f)
			{
				bloodAltar = ((Entity)npc).Center;
			}
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			Vector2 shootDir = Vector2.Normalize(targetPos - ((Entity)npc).Center);
			npc.noGravity = true;
			npc.noTileCollide = true;
			npc.dontTakeDamage = false;
			v.counting++;
			if (((Entity)npc).velocity.Y < 0f)
			{
				v.counting += (int)((Entity)npc).velocity.Y / -6;
			}
			if (Math.Abs(((Entity)npc).velocity.Y) > 16f)
			{
				v.counting += (int)((Entity)npc).velocity.X / 16;
			}
			if (npc.ai[0] > 0f && npc.life < npc.lifeMax / 2 && Main.expertMode)
			{
				if (--v.flux <= 0 && npc.ai[0] < 8f && npc.ai[1] == 0f)
				{
					npc.ai[0] = 8f;
					npc.netUpdate = true;
					goto IL_2642;
				}
			}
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
													if (num5 != 10f)
													{
														if (num5 == 11f)
														{
															npc.dontTakeDamage = true;
															((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
															invis = true;
															Main.LocalPlayer.AddBuff(ModContent.BuffType<VampiresCurseBuff>(), 1, true, false);
															if (npc.ai[1] < 500f && npc.ai[1] % 100f == 0f)
															{
																int randomOffset = Main.rand.Next(25) * ((Entity)npc).direction;
																if (Main.netMode != 1)
																{
																	for (int j = -6; j <= 6; j++)
																	{
																		Vector2 spawnPos2 = bloodAltar - new Vector2((float)(j * 96 + randomOffset), 384f);
																		int s2 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos2.X, (int)spawnPos2.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
																		Main.npc[s2].ai[0] = 7f;
																		Main.npc[s2].ai[1] = bloodAltar.Y + 80f;
																		((Entity)Main.npc[s2]).velocity.X = ((Entity)npc).direction;
																		((Entity)Main.npc[s2]).velocity.Y = 3f;
																		if (Main.netMode == 2 && s2 < 200)
																		{
																			NetMessage.SendData(23, -1, -1, (NetworkText)null, s2, 0f, 0f, 0f, 0, 0, 0);
																		}
																	}
																}
																((Entity)npc).direction = ((Entity)npc).direction * -1;
															}
															if ((npc.ai[1] += 1f) > 600f)
															{
																npc.ai[0] = 0f;
																npc.ai[1] = 0f;
																v.flux = 1800;
																npc.TargetClosest(true);
																npc.netUpdate = true;
															}
														}
													}
													else
													{
														npc.dontTakeDamage = true;
														((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
														invis = true;
														Main.LocalPlayer.AddBuff(ModContent.BuffType<VampiresCurseBuff>(), 1, true, false);
														if (npc.ai[1] < 500f && npc.ai[1] % 100f == 0f)
														{
															int randomOffset2 = Main.rand.Next(25) + 24;
															int randomUpwardDir = ((randomOffset2 < 24) ? 1 : (-1));
															if (Main.netMode != 1)
															{
																for (int k = 0; k < 5; k++)
																{
																	Vector2 spawnPos3 = bloodAltar - new Vector2((float)(((Entity)npc).direction * 640), (float)(96 * k - randomOffset2));
																	int s3 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos3.X, (int)spawnPos3.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
																	Main.npc[s3].ai[0] = 6f;
																	Main.npc[s3].ai[1] = bloodAltar.X + (float)(((Entity)npc).direction * 640);
																	((Entity)Main.npc[s3]).velocity.X = (float)((Entity)npc).direction * 6f;
																	((Entity)Main.npc[s3]).velocity.Y = (float)randomUpwardDir * 2f;
																	if (Main.netMode == 2 && s3 < 200)
																	{
																		NetMessage.SendData(23, -1, -1, (NetworkText)null, s3, 0f, 0f, 0f, 0, 0, 0);
																	}
																}
															}
															((Entity)npc).direction = ((Entity)npc).direction * -1;
														}
														if ((npc.ai[1] += 1f) > 600f)
														{
															npc.ai[0] = 0f;
															npc.ai[1] = 0f;
															v.flux = 1800;
															npc.TargetClosest(true);
															npc.netUpdate = true;
														}
													}
												}
												else
												{
													npc.dontTakeDamage = true;
													((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
													invis = true;
													Main.LocalPlayer.AddBuff(ModContent.BuffType<VampiresCurseBuff>(), 1, true, false);
													if (npc.ai[1] < 500f && npc.ai[1] % 100f == 0f)
													{
														int stop = Main.rand.Next(11) + 2;
														if (Main.netMode != 1)
														{
															for (int l = 0; l < 14; l++)
															{
																if (l < stop - 1 || l > stop + 1)
																{
																	Vector2 spawnPos4 = bloodAltar - new Vector2((float)(((Entity)npc).direction * 640), (float)(32 * l - 48));
																	int s4 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos4.X, (int)spawnPos4.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
																	Main.npc[s4].ai[0] = 5f;
																	Main.npc[s4].ai[1] = bloodAltar.X + (float)(((Entity)npc).direction * 640);
																	((Entity)Main.npc[s4]).velocity.X = (float)((Entity)npc).direction * 6f;
																	if (Main.netMode == 2 && s4 < 200)
																	{
																		NetMessage.SendData(23, -1, -1, (NetworkText)null, s4, 0f, 0f, 0f, 0, 0, 0);
																	}
																}
															}
														}
													}
													if ((npc.ai[1] += 1f) > 600f)
													{
														npc.ai[0] = 0f;
														npc.ai[1] = 0f;
														v.flux = 1800;
														npc.TargetClosest(true);
														npc.netUpdate = true;
													}
												}
											}
											else
											{
												((Entity)npc).direction = Math.Sign(shootDir.X);
												if (npc.ai[1] < 60f)
												{
													bloodAltar.Y -= 240f;
													((Entity)npc).velocity = ((Entity)npc).velocity + (bloodAltar - ((Entity)npc).Center) * MathHelper.Lerp(0.0018f, 0.009f, npc.ai[1] / 60f) * MathHelper.Min(1f, npc.ai[1] / 10f);
													((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(0.92f, 0.86f, npc.ai[1] / 60f);
													((Entity)npc).direction = Math.Sign(shootDir.X);
												}
												((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
												v.openMouth = (npc.ai[1] > 10f && npc.ai[1] < 20f) || (npc.ai[1] > 30f && npc.ai[1] < 40f) || (npc.ai[1] > 50f && npc.ai[1] < 60f);
												v.blood = true;
												v.rage = ((!(npc.ai[1] > 60f) && !(npc.ai[1] < 30f)) ? ((int)npc.ai[1] - 30) : 0);
												if (v.rage == 5)
												{
													SoundEngine.PlaySound(ref SoundID.Item29, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
												}
												if ((npc.ai[1] += 1f) > 60f)
												{
													if (Main.netMode != 1)
													{
														for (int m = 0; m < 20; m++)
														{
															Vector2 spawnPos5 = ((Entity)npc).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * (float)Main.rand.Next(20, 80);
															int s5 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos5.X, (int)spawnPos5.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
															Main.npc[s5].ai[0] = 0f;
															Main.npc[s5].ai[1] = 120f;
															((Entity)Main.npc[s5]).velocity = Vector2.Normalize(spawnPos5 - ((Entity)npc).Center) * 6f;
															if (Main.netMode == 2 && s5 < 200)
															{
																NetMessage.SendData(23, -1, -1, (NetworkText)null, s5, 0f, 0f, 0f, 0, 0, 0);
															}
														}
													}
													if (Main.netMode != 2)
													{
														int p = Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 20f * npc.scale, Main.rgbToHsl(Color.Red).X, 0f);
														Main.projectile[p].localAI[0] = 1f;
														Main.projectile[p].localAI[1] = 0.5f;
													}
													SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
													npc.ai[0] += Main.rand.Next(3) + 1;
													npc.ai[1] = 0f;
													v.blood = false;
													v.rage = 0;
													v.openMouth = false;
													npc.TargetClosest(true);
													npc.netUpdate = true;
												}
											}
										}
										else
										{
											((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
											if (npc.ai[1] == 0f)
											{
												npc.ai[2] = Utils.ToRotation(bloodAltar - ((Entity)npc).Center);
											}
											else if (npc.ai[1] > 0f && npc.ai[1] < 110f)
											{
												if (npc.ai[1] % 10f == 0f)
												{
													shootDir = Utils.ToRotationVector2(npc.ai[2]);
													if (Main.netMode != 1)
													{
														IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
														Vector2 val = ((Entity)npc).Center - Vector2.UnitY * 24f * npc.scale;
														Vector2 val2 = shootDir;
														double num6 = 0.8f * ((float)Math.PI * (npc.ai[1] / 120f) - (float)Math.PI / 2f) * (float)((Entity)npc).direction;
														val3 = default(Vector2);
														Projectile.NewProjectile(source_FromAI, val, Utils.RotatedBy(val2, num6, val3) * 9f, ModContent.ProjectileType<ViscountRipple2>(), RippleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
													}
													SoundEngine.PlaySound(ref ThoriumSounds.BloodAltar_Sound, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
												}
												else
												{
													v.openMouth = npc.ai[1] % 10f > 7f || npc.ai[1] % 10f < 3f;
												}
											}
											((Entity)npc).direction = Math.Sign(Utils.ToRotationVector2(npc.ai[2]).X);
											if ((npc.ai[1] += 1f) > 120f)
											{
												npc.ai[3] = npc.ai[0];
												npc.ai[0] = 1f;
												npc.ai[1] = 0f;
												npc.ai[2] = 0f;
												v.openMouth = false;
												if (masterMode)
												{
													npc.ai[1] += 30f;
													((Entity)npc).direction = Math.Sign(shootDir.X);
												}
												npc.TargetClosest(true);
												npc.netUpdate = true;
											}
										}
									}
									else
									{
										((Entity)npc).direction = Math.Sign(shootDir.X);
										if (npc.ai[1] < 60f)
										{
											targetPos.Y -= 280f;
											((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * MathHelper.Lerp(0.0018f, 0.009f, npc.ai[1] / 60f) * MathHelper.Min(1f, npc.ai[1] / 10f);
											((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(0.92f, 0.86f, npc.ai[1] / 60f);
											((Entity)npc).direction = Math.Sign(shootDir.X);
										}
										((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
										v.openMouth = (npc.ai[1] > 10f && npc.ai[1] < 20f) || (npc.ai[1] > 30f && npc.ai[1] < 40f) || (npc.ai[1] > 50f && npc.ai[1] < 60f);
										if (npc.ai[1] > 60f && npc.ai[1] % 3f == 0f)
										{
											if (Main.netMode != 1)
											{
												Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.NextVector2CircularEdge(Main.rand, 3f, 6f), ModContent.ProjectileType<ViscountBlood>(), RippleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
											}
											if (npc.ai[1] % 9f == 0f)
											{
												SoundEngine.PlaySound(ref SoundID.Item171, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
											}
										}
										v.blood = true;
										v.rage = ((!(npc.ai[1] > 60f) && !(npc.ai[1] < 30f)) ? ((int)npc.ai[1] - 30) : 0);
										if (v.rage == 5)
										{
											SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										}
										if ((npc.ai[1] += 1f) > 120f)
										{
											npc.ai[3] = npc.ai[0];
											npc.ai[0] = 1f;
											npc.ai[1] = 0f;
											v.blood = false;
											if (masterMode)
											{
												npc.ai[1] += 30f;
												((Entity)npc).direction = Math.Sign(shootDir.X);
											}
											npc.TargetClosest(true);
											npc.netUpdate = true;
										}
									}
								}
								else
								{
									((Entity)npc).direction = Math.Sign(shootDir.X);
									((Entity)npc).velocity = ((Entity)npc).velocity + (bloodAltar - new Vector2(0f, 240f) - ((Entity)npc).Center) * 0.0018f * MathHelper.Min(1f, npc.ai[1] / 10f);
									((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
									if (npc.ai[1] == 30f)
									{
										if (Main.netMode != 1)
										{
											for (int n = 0; n < 20; n++)
											{
												Vector2 spawnPos6 = ((Entity)npc).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * 80f;
												int s6 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos6.X, (int)spawnPos6.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
												Main.npc[s6].ai[0] = 2f;
												Main.npc[s6].ai[1] = 600f;
												Main.npc[s6].ai[2] = n * 30;
												Main.npc[s6].ai[3] = ((Entity)npc).whoAmI + 1;
												((Entity)Main.npc[s6]).velocity.X = (float)Math.Sign(spawnPos6.X) * 0.001f;
												if (Main.netMode == 2 && s6 < 200)
												{
													NetMessage.SendData(23, -1, -1, (NetworkText)null, s6, 0f, 0f, 0f, 0, 0, 0);
												}
											}
										}
										for (int num7 = 0; num7 < 16; num7++)
										{
											Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), new Vector2(((Entity)npc).position.X + (float)Main.rand.Next(((Entity)npc).width + 1), ((Entity)npc).position.Y + (float)Main.rand.Next(((Entity)npc).height + 1)), ((Entity)npc).velocity, 99, npc.scale);
										}
										SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
										npc.netUpdate = true;
									}
									if (npc.ai[1] >= 30f)
									{
										invis = true;
									}
									if ((npc.ai[1] += 1f) > 630f)
									{
										npc.ai[3] = npc.ai[0];
										npc.ai[0] = 1f;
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
									npc.ai[3] = targetPos.Y;
								}
								else if (npc.ai[1] < 60f)
								{
									targetPos.Y -= 280f;
									((Entity)npc).velocity = ((Entity)npc).velocity + (targetPos - ((Entity)npc).Center) * MathHelper.Lerp(0.0018f, 0.009f, npc.ai[1] / 60f) * MathHelper.Min(1f, npc.ai[1] / 10f);
									((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(0.92f, 0.86f, npc.ai[1] / 60f);
									((Entity)npc).direction = Math.Sign(shootDir.X);
								}
								else if (npc.ai[1] >= 60f && npc.ai[1] < 90f)
								{
									v.stomp = true;
									((Entity)npc).velocity.X = 0f;
									((Entity)npc).velocity.Y = (float)(0.0 - Math.Sin((float)Math.PI * (npc.ai[1] - 60f) / 30f));
								}
								else if (npc.ai[1] >= 90f && npc.ai[1] < 150f)
								{
									v.stomp = false;
									v.stomped = true;
									npc.noTileCollide = npc.ai[3] > ((Entity)npc).Bottom.Y;
									if (npc.collideY && npc.ai[3] <= ((Entity)npc).Bottom.Y && !npc.noTileCollide && ((Entity)npc).velocity.Y > 0f)
									{
										Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, Vector2.UnitY * 18f, 2f, 10f, 60, 480f, "Viscount's Fall"));
										if (Main.netMode != 1)
										{
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<ViscountStomp>(), StompDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<ViscountStomp2>(), StompDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
										}
										SoundEngine.PlaySound(ref SoundID.DeerclopsRubbleAttack, (Vector2?)new Vector2(((Entity)npc).Center.X, ((Entity)npc).Bottom.Y), (SoundUpdateCallback)null);
										((Entity)npc).velocity.Y = 0f;
									}
									else
									{
										((Entity)npc).velocity = Vector2.UnitY * 16f;
									}
									((Entity)npc).position = ((Entity)npc).position - ((Entity)npc).velocity * (ModContent.GetInstance<CompatConfig>().speedScale - 1f);
								}
								if (npc.ai[1] % (float)(legendaryMode ? 2 : (masterMode ? 5 : (Main.expertMode ? 10 : 20))) == 0f && !v.stomp && v.stomped && ((Entity)npc).velocity.Y == 0f)
								{
									for (int num8 = 64; num8 < 1600; num8++)
									{
										if (Collision.SolidCollision(bloodAltar - Vector2.UnitY * (float)num8, 0, 0))
										{
											bloodAltar.X += Main.rand.Next(-500, 501);
											bloodAltar.Y -= num8;
											bloodAltar.Y /= 16f;
											bloodAltar.Y = (int)bloodAltar.Y;
											bloodAltar.Y *= 16f;
											Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), bloodAltar, Vector2.Zero, ModContent.ProjectileType<ViscountRockSummon>(), StompDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
											break;
										}
									}
								}
								if ((npc.ai[1] += 1f) > 180f)
								{
									v.stomped = false;
									v.stomp = false;
									npc.ai[3] = npc.ai[0];
									npc.ai[0] = 1f;
									npc.ai[1] = 0f;
									if (masterMode)
									{
										npc.ai[1] += 30f;
										((Entity)npc).direction = Math.Sign(shootDir.X);
									}
									npc.TargetClosest(true);
									npc.netUpdate = true;
								}
							}
						}
						else
						{
							invis = true;
							if (npc.ai[1] == 0f)
							{
								if (Main.netMode != 1)
								{
									for (int num9 = 0; num9 < 20; num9++)
									{
										Vector2 spawnPos7 = ((Entity)npc).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * 80f;
										int s7 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos7.X, (int)spawnPos7.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
										Main.npc[s7].ai[0] = 2f;
										Main.npc[s7].ai[1] = 120f;
										Main.npc[s7].ai[3] = ((Entity)npc).whoAmI + 1;
										((Entity)Main.npc[s7]).velocity.X = (float)Math.Sign(spawnPos7.X) * 0.001f;
										if (Main.netMode == 2 && s7 < 200)
										{
											NetMessage.SendData(23, -1, -1, (NetworkText)null, s7, 0f, 0f, 0f, 0, 0, 0);
										}
									}
								}
								for (int num10 = 0; num10 < 16; num10++)
								{
									Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), new Vector2(((Entity)npc).position.X + (float)Main.rand.Next(((Entity)npc).width + 1), ((Entity)npc).position.Y + (float)Main.rand.Next(((Entity)npc).height + 1)), ((Entity)npc).velocity, 99, npc.scale);
								}
								SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
								npc.netUpdate = true;
							}
							if (npc.ai[1] == 30f)
							{
								((Entity)npc).velocity = new Vector2((float)Math.Sign(bloodAltar.X - ((Entity)npc).Center.X), 1f) * 12f / despawnDistanceMultiplier;
								((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X);
							}
							else if (npc.ai[1] > 90f)
							{
								((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
							}
							else if (npc.ai[1] > 30f && ((Entity)npc).Bottom.Y > bloodAltar.Y)
							{
								if (npc.ai[2] < 10f)
								{
									npc.ai[2] += 1f;
								}
								((Entity)npc).velocity = Vector2.Lerp(new Vector2((float)Math.Sign(shootDir.X), 1f) * 12f, Vector2.UnitX * (float)((Entity)npc).direction * 16f, npc.ai[2] / 10f) / despawnDistanceMultiplier;
							}
							if ((npc.ai[1] += 1f) > 120f)
							{
								npc.ai[3] = npc.ai[0];
								npc.ai[0] -= 1f;
								npc.ai[1] = 0f;
								npc.ai[2] = 0f;
								npc.TargetClosest(true);
								for (int num11 = 0; num11 < 16; num11++)
								{
									Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), new Vector2(((Entity)npc).position.X + (float)Main.rand.Next(((Entity)npc).width + 1), ((Entity)npc).position.Y + (float)Main.rand.Next(((Entity)npc).height + 1)), ((Entity)npc).velocity, 99, npc.scale);
								}
								SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
								npc.netUpdate = true;
							}
						}
					}
					else
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
						if (npc.ai[1] > 0f && npc.ai[1] < 110f)
						{
							if (npc.ai[1] % 20f == 0f)
							{
								if (Main.netMode != 1)
								{
									IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
									Vector2 val4 = ((Entity)npc).Center - Vector2.UnitY * 24f * npc.scale;
									Vector2 val5 = shootDir;
									double num12 = Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f);
									val3 = default(Vector2);
									Projectile.NewProjectile(source_FromAI2, val4, Utils.RotatedBy(val5, num12, val3) * 9f, ModContent.ProjectileType<ViscountRipple>(), RippleDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
								}
								SoundEngine.PlaySound(ref ThoriumSounds.BloodAltar_Sound, (Vector2?)((Entity)npc).position, (SoundUpdateCallback)null);
							}
							else
							{
								v.openMouth = npc.ai[1] % 20f > 15f || npc.ai[1] % 20f < 5f;
							}
						}
						if ((npc.ai[1] += 1f) > 120f)
						{
							npc.ai[0] = 1f;
							npc.ai[1] = 0f;
							if (masterMode)
							{
								npc.ai[1] += 30f;
								((Entity)npc).direction = Math.Sign(shootDir.X);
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
						((Entity)npc).direction = Math.Sign(shootDir.X);
					}
					else if (npc.ai[1] > 30f)
					{
						Vector2 moveTo = bloodAltar - new Vector2((float)(480 * ((Entity)npc).direction), 240f) - ((Entity)npc).Center;
						((Entity)npc).velocity = ((Entity)npc).velocity + moveTo * 0.0018f * MathHelper.Min(1f, npc.ai[1] / 10f);
						if (legendaryMode && ((Vector2)(ref moveTo)).Length() < ((Vector2)(ref ((Entity)npc).velocity)).Length() + 16f)
						{
							npc.ai[1] = 120f;
						}
					}
					((Entity)npc).velocity = ((Entity)npc).velocity * 0.92f;
					if ((npc.ai[1] += 1f) > 120f)
					{
						List<int> attacks = new List<int> { 3, 4, 5, 6, 7 };
						attacks.Remove((int)npc.ai[3]);
						attacks.Remove((int)npc.localAI[3]);
						if (npc.ai[3] == 3f)
						{
							attacks.Remove(7);
						}
						npc.ai[0] = attacks[Main.rand.Next(attacks.Count)];
						npc.ai[1] = 0f;
						npc.localAI[3] = npc.ai[3];
						npc.ai[3] = 0f;
						npc.TargetClosest(true);
						npc.netUpdate = true;
					}
				}
			}
			else
			{
				if (npc.ai[1] == 0f)
				{
					((Entity)npc).Center = (bossRush ? (targetPos - Vector2.UnitY * 240f) : bloodAltar);
					npc.netUpdate = true;
				}
				if ((npc.ai[1] += 1f) > 300f)
				{
					npc.ai[0] += 1f;
					npc.ai[1] = 0f;
					npc.TargetClosest(true);
					npc.netUpdate = true;
					for (int num13 = 0; num13 < 16; num13++)
					{
						Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), new Vector2(((Entity)npc).position.X + (float)Main.rand.Next(((Entity)npc).width + 1), ((Entity)npc).position.Y + (float)Main.rand.Next(((Entity)npc).height + 1)), ((Entity)npc).velocity, 99, npc.scale);
					}
				}
				else
				{
					if (Main.netMode != 1 && npc.ai[1] % 5f == 0f && npc.ai[1] < 180f)
					{
						Vector2 spawnPos8 = ((Entity)npc).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * 320f;
						int s8 = NPC.NewNPC(((Entity)npc).GetSource_FromAI((string)null), (int)spawnPos8.X, (int)spawnPos8.Y, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
						Main.npc[s8].ai[0] = 1f;
						Main.npc[s8].ai[1] = npc.ai[1];
						Main.npc[s8].ai[2] = 300f;
						Main.npc[s8].ai[3] = ((Entity)npc).whoAmI + 1;
						if (Main.netMode == 2 && s8 < 200)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, s8, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					if (shootDir.X != 0f)
					{
						((Entity)npc).direction = Math.Sign(shootDir.X);
					}
					npc.alpha = 255;
					invis = true;
					npc.dontTakeDamage = true;
				}
			}
			goto IL_2642;
		}
		goto IL_26a3;
		IL_26a3:
		if (npc.ModNPC is BiteyBaby)
		{
			float num5 = npc.ai[0];
			if (num5 != 1f)
			{
				if (num5 != 2f && num5 != 3f)
				{
					if (num5 != 5f && num5 != 6f)
					{
						if (num5 != 7f)
						{
							if (((Entity)npc).velocity.X != 0f)
							{
								npc.spriteDirection = (((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X));
							}
							if (npc.ai[0] == 0f && (npc.ai[1] -= 1f) == 0f)
							{
								npc.StrikeInstantKill();
							}
						}
						else
						{
							npc.behindTiles = true;
							npc.alpha = 0;
							npc.localAI[3] = 1f;
							npc.dontTakeDamage = true;
							if (((Entity)npc).velocity.X != 0f)
							{
								npc.spriteDirection = (((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X));
							}
							if ((npc.ai[2] += 1f) % 20f == 0f)
							{
								((Entity)npc).velocity.X *= -1f;
							}
							if (((Entity)npc).Bottom.Y > npc.ai[1])
							{
								((Entity)npc).position = Vector2.Zero;
								npc.StrikeInstantKill();
							}
						}
					}
					else
					{
						npc.behindTiles = true;
						npc.alpha = 0;
						npc.localAI[3] = 1f;
						npc.dontTakeDamage = true;
						if (((Entity)npc).velocity.X != 0f)
						{
							npc.spriteDirection = (((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X));
						}
						if (npc.ai[0] == 6f && (npc.ai[2] += 1f) % 30f == 0f)
						{
							((Entity)npc).velocity.Y *= -1f;
						}
						if ((((Entity)npc).direction < 0) ? (((Entity)npc).Center.X < npc.ai[1]) : (((Entity)npc).Center.X > npc.ai[1]))
						{
							((Entity)npc).position = Vector2.Zero;
							npc.StrikeInstantKill();
						}
					}
				}
				else if (npc.ai[1] < npc.ai[2] && npc.ai[1] > npc.ai[2] - 150f && npc.ai[2] - 240f > 0f)
				{
					npc.ai[1] -= 1f;
					NPC owner = Main.npc[(int)npc.ai[3] - 1];
					Vector2 shootDir2 = Vector2.Normalize(((Entity)Main.player[owner.target]).Center - ((Entity)npc).Center);
					if (npc.ai[1] > npc.ai[2] - 30f)
					{
						((Entity)npc).velocity.X = (float)Math.Sign(((Entity)npc).Center.X - ((Entity)owner).Center.X) * 16f;
					}
					else if (npc.ai[1] > npc.ai[2] - 45f)
					{
						((Entity)npc).velocity.Y += Math.Sign(shootDir2.Y);
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.93f;
					}
					else if (npc.ai[1] == npc.ai[2] - 45f)
					{
						((Entity)npc).velocity.X = (float)Math.Sign(shootDir2.X) * 0.2f;
					}
					else
					{
						if (Math.Abs(((Entity)npc).velocity.X) < 16f)
						{
							((Entity)npc).velocity.X += (float)Math.Sign(((Entity)npc).velocity.X) * 0.2f;
						}
						((Entity)npc).velocity.Y *= 0.93f;
					}
					npc.spriteDirection = (((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X));
					if (!legendaryMode)
					{
						npc.dontTakeDamage = false;
						npc.life = npc.lifeMax;
						if (npc.justHit)
						{
							npc.ai[2] = -1f;
							npc.netUpdate = true;
						}
					}
					if (npc.localAI[3] < 1f)
					{
						npc.localAI[3] += 0.1f;
					}
				}
				else
				{
					if (npc.localAI[3] > 0f)
					{
						npc.localAI[3] -= 0.1f;
					}
					npc.dontTakeDamage = true;
					if (npc.ai[1] <= 0f || ((Vector2)(ref ((Entity)npc).velocity)).Length() == 0f)
					{
						npc.StrikeInstantKill();
						Gore.NewGore(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).position, Vector2.Zero, 99, npc.scale);
					}
					else
					{
						Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
						while (enumerator.MoveNext())
						{
							NPC other = enumerator.Current;
							if (((Entity)other).whoAmI != ((Entity)npc).whoAmI && other.type == npc.type && ((Entity)npc).Distance(((Entity)other).Center) < 32f)
							{
								((Entity)npc).velocity = ((Entity)npc).velocity - Vector2.Normalize(((Entity)other).Center - ((Entity)npc).Center);
								break;
							}
						}
						npc.ai[1] -= 1f;
						NPC owner2 = Main.npc[(int)npc.ai[3] - 1];
						((Entity)npc).position = ((Entity)npc).position + ((Entity)owner2).velocity * ModContent.GetInstance<CompatConfig>().speedScale;
						((Entity)npc).velocity = ((Entity)npc).velocity + Vector2.Normalize(((Entity)owner2).Center - ((Entity)npc).Center) * 0.75f;
						float num14 = ((Entity)npc).Distance(((Entity)owner2).Center);
						val3 = Utils.Size(((Entity)owner2).Hitbox);
						if (num14 > ((Vector2)(ref val3)).Length() * 0.2f)
						{
							((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
						}
						if (!((Entity)owner2).active)
						{
							npc.StrikeInstantKill();
						}
					}
					if (Utils.HasNaNs(((Entity)npc).velocity))
					{
						((Entity)npc).velocity = Vector2.Zero;
						npc.spriteDirection = (((Entity)npc).direction = 1);
					}
					else if (((Entity)npc).velocity.X != 0f)
					{
						npc.spriteDirection = (((Entity)npc).direction = Math.Sign(((Entity)npc).position.X - ((Entity)npc).oldPosition.X));
					}
				}
			}
			else
			{
				if ((npc.ai[1] += 1f) < npc.ai[2])
				{
					NPC owner3 = Main.npc[(int)npc.ai[3] - 1];
					((Entity)npc).velocity = ((Entity)npc).velocity + Vector2.Normalize(((Entity)owner3).Center - ((Entity)npc).Center) * 0.23f;
					float num15 = ((Entity)npc).Distance(((Entity)owner3).Center);
					val3 = Utils.Size(((Entity)owner3).Hitbox);
					if (num15 > ((Vector2)(ref val3)).Length() * 0.25f)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
					}
					if (!((Entity)owner3).active)
					{
						npc.StrikeInstantKill();
					}
				}
				else
				{
					npc.StrikeInstantKill();
				}
				if (((Entity)npc).velocity.X != 0f)
				{
					npc.spriteDirection = (((Entity)npc).direction = Math.Sign(((Entity)npc).velocity.X));
				}
				npc.dontTakeDamage = true;
			}
			if (npc.alpha > 0)
			{
				npc.alpha -= 17;
			}
		}
		return false;
		IL_2642:
		if (npc.alpha > 0 && !invis)
		{
			npc.alpha -= 17;
		}
		if (npc.alpha < 255 && invis)
		{
			npc.alpha += 17;
		}
		npc.spriteDirection = -((Entity)npc).direction;
		npc.rotation = ((Entity)npc).velocity.X / 30f;
		goto IL_26a3;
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		BiteyBaby b = (BiteyBaby)(object)((modNPC is BiteyBaby) ? modNPC : null);
		if (b != null && npc.localAI[3] > 0f)
		{
			float glowColor = npc.localAI[3] * 0.1f;
			Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)b).Texture, (AssetRequestMode)2).Value;
			int textureHeight = texture.Height / Main.npcFrameCount[npc.type];
			Vector2 center = ((Entity)npc).Bottom - screenPosition;
			center.Y += (float)(-textureHeight) * npc.scale + 4f + (float)(textureHeight / 2) * npc.scale;
			for (int i = 0; i < 4; i++)
			{
				Vector2 val = center;
				Rectangle? val2 = npc.frame;
				Color red = Color.Red;
				((Color)(ref red)).A = 0;
				sprite.Draw(texture, val, val2, red * npc.Opacity * glowColor, npc.rotation, new Vector2((float)texture.Width, (float)textureHeight) * 0.5f, npc.scale, (SpriteEffects)(npc.spriteDirection > 0), 0f);
			}
		}
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			Viscount v = (Viscount)(object)((modNPC2 is Viscount) ? modNPC2 : null);
			if (v != null && v.blood && v.rage > 0)
			{
				Vector2 center2 = ((Entity)npc).Center - screenPosition;
				center2 += new Vector2(12f * (float)(-npc.spriteDirection), 8f);
				Texture2D texture2 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value;
				float colorFade = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)v.rage / 30f), default(Vector2)).Y;
				sprite.Draw(texture2, center2, (Rectangle?)null, new Color(255, 55, 25, 0) * colorFade, npc.rotation, Utils.Size(texture2) * 0.5f, npc.scale * 1.5f * colorFade, (SpriteEffects)0, 0f);
				sprite.Draw(texture2, center2, (Rectangle?)null, new Color(200, 200, 200, 0) * colorFade, npc.rotation, Utils.Size(texture2) * 0.5f, npc.scale * 0.5f * colorFade, (SpriteEffects)0, 0f);
			}
		}
	}

	public override void HitEffect(NPC npc, HitInfo hit)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumRework.Disabled && npc.ModNPC is BiteyBaby && !npc.dontTakeDamage && npc.ai[0] == 3f && npc.ai[3] > 0f)
		{
			Main.npc[(int)npc.ai[3] - 1].StrikeNPC(hit, false, false);
			npc.life = npc.lifeMax;
		}
	}

	public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
	{
		if (ThoriumRework.Disabled)
		{
			return true;
		}
		if (npc.ModNPC is BiteyBaby)
		{
			if (npc.ai[0] == 0f || npc.ai[0] == 1f)
			{
				return false;
			}
			if (npc.ai[0] == 3f && !npc.dontTakeDamage)
			{
				return false;
			}
		}
		if (npc.ModNPC is Viscount)
		{
			if (npc.alpha == 0)
			{
				return !npc.dontTakeDamage;
			}
			return false;
		}
		return true;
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
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			ModBuff debuff = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("RottingBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 180, true, false);
			}
			target.AddBuff(148, 300, true, false);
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
		}
	}

	public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (ThoriumRework.Disabled || !(npc.ModNPC is BiteyBaby))
		{
			return null;
		}
		return false;
	}
}
