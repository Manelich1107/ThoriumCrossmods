using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public abstract class OrbitalLayerBase : PlayerDrawLayer
{
	public abstract bool Front { get; }

	public override Position GetDefaultPosition()
	{
		if (!Front)
		{
			return (Position)(object)PlayerDrawLayers.BeforeFirstVanillaLayer;
		}
		return (Position)(object)PlayerDrawLayers.AfterLastVanillaLayer;
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawInfo.shadow != 0f)
		{
			return false;
		}
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		if (modPlayer.orbital && (modPlayer.tideOrb > 0 || modPlayer.boneArmor > 0 || modPlayer.Empowerments.ActiveEmpowerments.Count > 0 || modPlayer.clericSetCrosses > 0 || modPlayer.magicCast > 0 || modPlayer.lodestoneStage > 0 || modPlayer.circuitStage > 0 || modPlayer.accIncandescentAlacrityCanDrawAcc || modPlayer.bloodCharge > 0 || modPlayer.setCryomancer || modPlayer.accCapeoftheSurvivor))
		{
			return true;
		}
		return false;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d50: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1394: Unknown result type (might be due to invalid IL or missing references)
		//IL_1399: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_101b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Unknown result type (might be due to invalid IL or missing references)
		//IL_103e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1048: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_1891: Unknown result type (might be due to invalid IL or missing references)
		//IL_1896: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1695: Unknown result type (might be due to invalid IL or missing references)
		//IL_169a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1204: Unknown result type (might be due to invalid IL or missing references)
		//IL_1067: Unknown result type (might be due to invalid IL or missing references)
		//IL_1069: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Unknown result type (might be due to invalid IL or missing references)
		//IL_108d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1092: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1145: Unknown result type (might be due to invalid IL or missing references)
		//IL_114f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1154: Unknown result type (might be due to invalid IL or missing references)
		//IL_110f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1119: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1467: Unknown result type (might be due to invalid IL or missing references)
		//IL_146e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1474: Unknown result type (might be due to invalid IL or missing references)
		//IL_1476: Unknown result type (might be due to invalid IL or missing references)
		//IL_147b: Unknown result type (might be due to invalid IL or missing references)
		//IL_147d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1489: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_141b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1428: Unknown result type (might be due to invalid IL or missing references)
		//IL_142e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1430: Unknown result type (might be due to invalid IL or missing references)
		//IL_1435: Unknown result type (might be due to invalid IL or missing references)
		//IL_1437: Unknown result type (might be due to invalid IL or missing references)
		//IL_1443: Unknown result type (might be due to invalid IL or missing references)
		//IL_1456: Unknown result type (might be due to invalid IL or missing references)
		//IL_145c: Unknown result type (might be due to invalid IL or missing references)
		//IL_145e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_1227: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Unknown result type (might be due to invalid IL or missing references)
		//IL_123f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1249: Unknown result type (might be due to invalid IL or missing references)
		//IL_124e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1258: Unknown result type (might be due to invalid IL or missing references)
		//IL_1285: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Unknown result type (might be due to invalid IL or missing references)
		//IL_128f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1296: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12be: Unknown result type (might be due to invalid IL or missing references)
		//IL_115a: Unknown result type (might be due to invalid IL or missing references)
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_1170: Unknown result type (might be due to invalid IL or missing references)
		//IL_1177: Unknown result type (might be due to invalid IL or missing references)
		//IL_117b: Unknown result type (might be due to invalid IL or missing references)
		//IL_118d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_14dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1537: Unknown result type (might be due to invalid IL or missing references)
		//IL_1555: Unknown result type (might be due to invalid IL or missing references)
		//IL_155a: Unknown result type (might be due to invalid IL or missing references)
		//IL_155f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1576: Unknown result type (might be due to invalid IL or missing references)
		//IL_1588: Unknown result type (might be due to invalid IL or missing references)
		//IL_1592: Unknown result type (might be due to invalid IL or missing references)
		//IL_1599: Unknown result type (might be due to invalid IL or missing references)
		//IL_159e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16db: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12da: Unknown result type (might be due to invalid IL or missing references)
		//IL_12df: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1310: Unknown result type (might be due to invalid IL or missing references)
		//IL_1315: Unknown result type (might be due to invalid IL or missing references)
		//IL_1324: Unknown result type (might be due to invalid IL or missing references)
		//IL_132b: Unknown result type (might be due to invalid IL or missing references)
		//IL_132f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1341: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_190d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1913: Unknown result type (might be due to invalid IL or missing references)
		//IL_191d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1922: Unknown result type (might be due to invalid IL or missing references)
		//IL_192c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1959: Unknown result type (might be due to invalid IL or missing references)
		//IL_195e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1963: Unknown result type (might be due to invalid IL or missing references)
		//IL_196a: Unknown result type (might be due to invalid IL or missing references)
		//IL_197c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1986: Unknown result type (might be due to invalid IL or missing references)
		//IL_198d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1992: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1706: Unknown result type (might be due to invalid IL or missing references)
		//IL_170c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1716: Unknown result type (might be due to invalid IL or missing references)
		//IL_171b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1725: Unknown result type (might be due to invalid IL or missing references)
		//IL_1752: Unknown result type (might be due to invalid IL or missing references)
		//IL_1757: Unknown result type (might be due to invalid IL or missing references)
		//IL_175c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1773: Unknown result type (might be due to invalid IL or missing references)
		//IL_1785: Unknown result type (might be due to invalid IL or missing references)
		//IL_178f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1796: Unknown result type (might be due to invalid IL or missing references)
		//IL_179b: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1612: Unknown result type (might be due to invalid IL or missing references)
		//IL_161c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1623: Unknown result type (might be due to invalid IL or missing references)
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_1639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19da: Unknown result type (might be due to invalid IL or missing references)
		//IL_19df: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_180a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1811: Unknown result type (might be due to invalid IL or missing references)
		//IL_1815: Unknown result type (might be due to invalid IL or missing references)
		//IL_1827: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		Color lightColor = Lighting.GetColor((int)((drawInfo.Position.X + (float)(((Entity)drawPlayer).width / 2)) / 16f), (int)((drawInfo.Position.Y + (float)(((Entity)drawPlayer).height / 2)) / 16f));
		if (((ThoriumConfigClient.Instance.ShowEmpowermentOrbs && ((Entity)drawPlayer).whoAmI == Main.myPlayer) || (ThoriumConfigClient.Instance.ShowOthersEmpowermentOrbs && ((Entity)drawPlayer).whoAmI != Main.myPlayer)) && modPlayer.Empowerments.ActiveEmpowerments.Count > 0)
		{
			Vector2 rotation = modPlayer.orbitalRotation4;
			List<float> timeFactors = modPlayer.Empowerments.ActiveEmpowerments.ConvertAll((byte t) => (float)Math.PI * 2f * (modPlayer.Empowerments.Timers[t].percent / modPlayer.Empowerments.PercentSum));
			timeFactors.AddRange(new float[modPlayer.Empowerments.Timers.Count - timeFactors.Count]);
			rotation = Utils.RotatedBy(rotation, (double)(timeFactors[timeFactors.Count - 1] / 2f - timeFactors[0] / 2f), default(Vector2));
			List<Tuple<Vector2, byte>> rotations = new List<Tuple<Vector2, byte>>();
			for (byte i = 0; i < timeFactors.Count; i++)
			{
				if (((!Front && rotation.Y <= 0f) || (Front && rotation.Y > 0f)) && timeFactors[i] > 0f)
				{
					rotations.Add(new Tuple<Vector2, byte>(rotation, modPlayer.Empowerments.ActiveEmpowerments[i]));
				}
				if (i + 1 < timeFactors.Count)
				{
					rotation = Utils.RotatedBy(rotation, (double)(0f - (timeFactors[i] / 2f + timeFactors[i + 1] / 2f)), default(Vector2));
				}
			}
			if (rotations.Count > 0)
			{
				rotations.Sort((Tuple<Vector2, byte> v1, Tuple<Vector2, byte> v2) => v1.Item1.Y.CompareTo(v2.Item1.Y));
				DrawData data = default(DrawData);
				for (int i2 = 0; i2 < rotations.Count; i2++)
				{
					EmpowermentTimer timer = modPlayer.Empowerments.Timers[rotations[i2].Item2];
					Texture2D texture = EmpowermentLoader.OrbTextures[timer.Type].Value;
					float level = 0.6f;
					float scale = level + rotations[i2].Item1.Y * 0.15f;
					Color color = lightColor * 4f * timer.percent;
					Vector2 position = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(rotations[i2].Item1.X * ((float)((Entity)drawPlayer).width + (float)texture.Width * 0.75f * level), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2 + 5) * drawPlayer.gravDir);
					Vector2 origin = Utils.Size(texture) * 0.5f;
					SpriteEffects effects = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					((DrawData)(ref data))._002Ector(texture, position - Main.screenPosition, (Rectangle?)null, color, 0f, origin, scale, effects, 0f);
					drawInfo.DrawDataCache.Add(data);
				}
			}
		}
		if (modPlayer.tideOrb > 0)
		{
			Texture2D texture2 = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/BossThePrimordials/Aqua/TideTurnerOrb_Texture", (AssetRequestMode)2).Value;
			Vector2 rotation2 = modPlayer.orbitalRotation5;
			int frame = modPlayer.tideOrbFrame;
			int frameSize = texture2.Height / 10;
			float addrotation = (float)Math.PI * 2f / (float)modPlayer.tideOrb;
			DrawData data2 = default(DrawData);
			for (int i3 = 0; i3 < modPlayer.tideOrb; i3++)
			{
				if (i3 > 0)
				{
					rotation2 = Utils.RotatedBy(rotation2, (double)addrotation, default(Vector2));
				}
				if ((!Front && rotation2.Y < 0f) || (Front && rotation2.Y >= 0f))
				{
					Vector2 position2 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation2.X * ((float)((Entity)drawPlayer).width + (float)texture2.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					position2.X -= 8f;
					float scale2 = 0.87f + rotation2.Y * 0.13f;
					Vector2 origin2 = Utils.Size(texture2) / 10f * 0.5f * scale2;
					SpriteEffects effects2 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color2 = Color.White;
					color2 = Color.Lerp(color2, color2 * 0.7f, Math.Abs(rotation2.Y - 1f) * 0.5f);
					((Color)(ref color2)).A = 190;
					((DrawData)(ref data2))._002Ector(texture2, position2 - Main.screenPosition, (Rectangle?)new Rectangle(0, frameSize * frame, texture2.Width, frameSize), color2, 0f, origin2, scale2, effects2, 0f);
					drawInfo.DrawDataCache.Add(data2);
				}
			}
		}
		if (modPlayer.boneArmor > 0)
		{
			Texture2D texture3 = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Healer/MarrowScepterPro_Texture", (AssetRequestMode)2).Value;
			Vector2 rotation3 = modPlayer.orbitalRotation6;
			float addrotation2 = (float)Math.PI * 2f / (float)modPlayer.boneArmor;
			DrawData data3 = default(DrawData);
			for (int i4 = 0; i4 < modPlayer.boneArmor; i4++)
			{
				if (i4 > 0)
				{
					rotation3 = Utils.RotatedBy(rotation3, (double)addrotation2, default(Vector2));
				}
				if ((!Front && rotation3.Y < 0f) || (Front && rotation3.Y >= 0f))
				{
					Vector2 position3 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation3.X * ((float)((Entity)drawPlayer).width + (float)texture3.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					float scale3 = 1.25f + rotation3.Y * 0.1f;
					Vector2 origin3 = Utils.Size(texture3) * 0.5f * scale3;
					SpriteEffects effects3 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color3 = Color.Lerp(lightColor, lightColor * 0.7f, Math.Abs(rotation3.Y - 1f) * 0.5f);
					((Color)(ref color3)).A = 190;
					((DrawData)(ref data3))._002Ector(texture3, position3 - Main.screenPosition, (Rectangle?)null, color3, modPlayer.rotation, origin3, scale3, effects3, 0f);
					drawInfo.DrawDataCache.Add(data3);
				}
			}
		}
		if (modPlayer.crystalArmor > 0)
		{
			Texture2D texture4 = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Healer/GlitteringScepterPro_Texture", (AssetRequestMode)2).Value;
			Vector2 rotation4 = modPlayer.orbitalRotation7;
			float addrotation3 = (float)Math.PI * 2f / (float)modPlayer.crystalArmor;
			int frameSize2 = texture4.Height / 3;
			DrawData data4 = default(DrawData);
			for (int i5 = 0; i5 < modPlayer.crystalArmor; i5++)
			{
				if (i5 > 0)
				{
					rotation4 = Utils.RotatedBy(rotation4, (double)addrotation3, default(Vector2));
				}
				int frame2 = i5;
				if ((!Front && rotation4.Y < 0f) || (Front && rotation4.Y >= 0f))
				{
					Vector2 position4 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation4.X * ((float)((Entity)drawPlayer).width + (float)texture4.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					position4.X -= 3f;
					float scale4 = 1.25f + rotation4.Y * 0.1f;
					Vector2 origin4 = Utils.Size(texture4) / 3f * 0.5f * scale4;
					SpriteEffects effects4 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color4 = Color.White * 0.75f;
					((Color)(ref color4)).A = 190;
					((DrawData)(ref data4))._002Ector(texture4, position4 - Main.screenPosition, (Rectangle?)new Rectangle(0, frameSize2 * frame2, texture4.Width, frameSize2), color4, 0f, origin4, scale4, effects4, 0f);
					drawInfo.DrawDataCache.Add(data4);
				}
			}
		}
		if (modPlayer.clericSetCrosses > 0)
		{
			Texture2D texture5 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Cross", (AssetRequestMode)2).Value;
			Vector2 rotation5 = modPlayer.orbitalRotation3;
			float addrotation4 = (float)Math.PI * 2f / (float)modPlayer.clericSetCrosses;
			DrawData data5 = default(DrawData);
			for (int i6 = 0; i6 < modPlayer.clericSetCrosses; i6++)
			{
				if (i6 > 0)
				{
					rotation5 = Utils.RotatedBy(rotation5, (double)addrotation4, default(Vector2));
				}
				if ((!Front && rotation5.Y < 0f) || (Front && rotation5.Y >= 0f))
				{
					Vector2 position5 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation5.X * ((float)((Entity)drawPlayer).width + (float)texture5.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					position5.Y += 4f;
					float scale5 = 0.87f + rotation5.Y * 0.13f;
					Vector2 origin5 = Utils.Size(texture5) * 0.5f * scale5;
					SpriteEffects effects5 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color5 = Color.White;
					color5 = Color.Lerp(color5, color5 * 0.7f, Math.Abs(rotation5.Y - 1f) * 0.5f);
					((Color)(ref color5)).A = 190;
					((DrawData)(ref data5))._002Ector(texture5, position5 - Main.screenPosition, (Rectangle?)null, color5, 0f, origin5, scale5, effects5, 0f);
					drawInfo.DrawDataCache.Add(data5);
				}
			}
		}
		if (modPlayer.setCryomancer)
		{
			Texture2D texture6 = ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/Cryomancer_Glow", (AssetRequestMode)2).Value;
			Vector2 rotation6 = modPlayer.orbitalRotation8;
			float addrotation5 = (float)Math.PI * 2f;
			DrawData data6 = default(DrawData);
			for (int i7 = 0; i7 < 1; i7++)
			{
				if (i7 > 0)
				{
					rotation6 = Utils.RotatedBy(rotation6, (double)addrotation5, default(Vector2));
				}
				if ((!Front && rotation6.Y < 0f) || (Front && rotation6.Y >= 0f))
				{
					Vector2 position6 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation6.X * ((float)((Entity)drawPlayer).width + (float)texture6.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					position6.Y += 6f;
					float scale6 = 0.87f + rotation6.Y * 0.13f;
					Vector2 origin6 = Utils.Size(texture6) * 0.5f * scale6;
					SpriteEffects effects6 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color6 = Color.Lerp(lightColor, lightColor * 0.7f, Math.Abs(rotation6.Y - 1f) * 0.5f);
					((Color)(ref color6)).A = 190;
					((DrawData)(ref data6))._002Ector(texture6, position6 - Main.screenPosition, (Rectangle?)null, color6, modPlayer.setCryomancerRotation, origin6, scale6, effects6, 0f);
					drawInfo.DrawDataCache.Add(data6);
				}
			}
		}
		if (modPlayer.magicCast > 0)
		{
			Texture2D texture7 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/MagicCast", (AssetRequestMode)2).Value;
			Vector2 rotation7 = modPlayer.orbitalRotation9;
			float addrotation6 = (float)Math.PI * 2f / (float)modPlayer.magicCast;
			DrawData data7 = default(DrawData);
			for (int i8 = 0; i8 < modPlayer.magicCast; i8++)
			{
				if (i8 > 0)
				{
					rotation7 = Utils.RotatedBy(rotation7, (double)addrotation6, default(Vector2));
				}
				Color brightColor = Color.White;
				if ((modPlayer.accMurkyCatalyst && modPlayer.magicCast >= MurkyCatalyst.CastsRequired - 1) || (modPlayer.smotheringBand && modPlayer.magicCast >= SmotheringBand.CastsRequired - 1))
				{
					texture7 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/MagicCast2", (AssetRequestMode)2).Value;
				}
				else
				{
					brightColor = Color.White * 0.8f;
				}
				if ((!Front && rotation7.Y < 0f) || (Front && rotation7.Y >= 0f))
				{
					Vector2 position7 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation7.X * ((float)((Entity)drawPlayer).width + (float)texture7.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					position7.Y += 6f;
					float scale7 = 0.87f + rotation7.Y * 0.13f;
					Vector2 origin7 = Utils.Size(texture7) * 0.5f * scale7;
					SpriteEffects effects7 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color7 = Color.Lerp(brightColor, brightColor * 0.7f, Math.Abs(rotation7.Y - 1f) * 0.5f);
					((DrawData)(ref data7))._002Ector(texture7, position7 - Main.screenPosition, (Rectangle?)null, color7, 0f, origin7, scale7, effects7, 0f);
					drawInfo.DrawDataCache.Add(data7);
				}
			}
		}
		if (modPlayer.accCapeoftheSurvivor)
		{
			Texture2D texture8 = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Donate/CapeoftheSurvivor_Texture", (AssetRequestMode)2).Value;
			Vector2 rotation8 = modPlayer.orbitalRotation10;
			if ((!Front && rotation8.Y < 0f) || (Front && rotation8.Y >= 0f))
			{
				Vector2 position8 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation8.X * ((float)((Entity)drawPlayer).width + (float)texture8.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
				float scale8 = 0.87f + rotation8.Y * 0.13f;
				Vector2 origin8 = Utils.Size(texture8) * 0.5f * scale8;
				SpriteEffects effects8 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
				Color color8 = Color.Lerp(lightColor, lightColor * 0.7f, Math.Abs(rotation8.Y - 1f) * 0.5f);
				((Color)(ref color8)).A = 190;
				DrawData data8 = default(DrawData);
				((DrawData)(ref data8))._002Ector(texture8, position8 - Main.screenPosition, (Rectangle?)null, color8, 0f, origin8, scale8, effects8, 0f);
				drawInfo.DrawDataCache.Add(data8);
				if (modPlayer.accCapeSurvivorTimer < 0)
				{
					int valueDecrease = 255 - Math.Abs(modPlayer.accCapeSurvivorTimer);
					color8 = new Color(255, valueDecrease, valueDecrease, 100) * 0.75f;
				}
				else
				{
					int valueDecrease2 = 255 - modPlayer.accCapeSurvivorTimer / 2;
					color8 = new Color(valueDecrease2 - 100, valueDecrease2, 255, 100) * 0.75f;
				}
				DrawData data9 = default(DrawData);
				((DrawData)(ref data9))._002Ector(texture8, position8 - Main.screenPosition, (Rectangle?)null, color8, 0f, origin8, scale8, effects8, 0f);
				drawInfo.DrawDataCache.Add(data9);
			}
		}
		if (modPlayer.lodestoneStage > 0)
		{
			Texture2D texture9 = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Lodestone/LodeStoneFaceGuard_Texture", (AssetRequestMode)2).Value;
			Vector2 rotation9 = modPlayer.orbitalRotation3;
			float addrotation7 = (float)Math.PI * 2f / (float)modPlayer.lodestoneStage;
			DrawData data10 = default(DrawData);
			for (int i9 = 0; i9 < modPlayer.lodestoneStage; i9++)
			{
				if (i9 > 0)
				{
					rotation9 = Utils.RotatedBy(rotation9, (double)addrotation7, default(Vector2));
				}
				if ((!Front && rotation9.Y < 0f) || (Front && rotation9.Y >= 0f))
				{
					Vector2 position9 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation9.X * ((float)((Entity)drawPlayer).width + (float)texture9.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					float scale9 = 0.87f + rotation9.Y * 0.13f;
					Vector2 origin9 = Utils.Size(texture9) * 0.5f * scale9;
					SpriteEffects effects9 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color9 = Color.Lerp(lightColor, lightColor * 0.7f, Math.Abs(rotation9.Y - 1f) * 0.5f);
					((Color)(ref color9)).A = 190;
					((DrawData)(ref data10))._002Ector(texture9, position9 - Main.screenPosition, (Rectangle?)null, color9, 0f, origin9, scale9, effects9, 0f);
					drawInfo.DrawDataCache.Add(data10);
				}
			}
		}
		if (modPlayer.bloodCharge > 0)
		{
			Texture2D texture10 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/DemonBloodCharge", (AssetRequestMode)2).Value;
			Vector2 rotation10 = modPlayer.orbitalRotation2;
			int frame3 = modPlayer.bloodChargeFrame;
			int frameSize3 = texture10.Height / 10;
			float addrotation8 = (float)Math.PI * 2f / (float)modPlayer.bloodCharge;
			float addVrotation = (float)Main.GameUpdateCount * 0.01f;
			Vector2 vrotation = Utils.RotatedBy(new Vector2(rotation10.X, 0f), (double)addVrotation, default(Vector2));
			DrawData data11 = default(DrawData);
			for (int i10 = 0; i10 < modPlayer.bloodCharge; i10++)
			{
				if (i10 > 0)
				{
					if (modPlayer.bloodCharge % 2 == 0)
					{
						rotation10 = Utils.RotatedBy(rotation10, 3.1415927410125732, default(Vector2));
						vrotation = Utils.RotatedBy(new Vector2(rotation10.X, 0f), (double)(addVrotation + (float)(i10 / 2) * addrotation8), default(Vector2));
					}
					else
					{
						rotation10 = Utils.RotatedBy(rotation10, (double)addrotation8, default(Vector2));
						vrotation = Utils.RotatedBy(new Vector2(rotation10.X, 0f), (double)(addVrotation + (float)i10 * addrotation8), default(Vector2));
					}
				}
				if ((!Front && rotation10.Y < 0f) || (Front && rotation10.Y >= 0f))
				{
					Vector2 position10 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + vrotation.X * ((float)((Entity)drawPlayer).width + (float)texture10.Width * 0.4f + (float)(drawPlayer.mount.PlayerOffsetHitbox * 2)), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2) + vrotation.Y * (float)(((Entity)drawPlayer).height - drawPlayer.mount.PlayerOffsetHitbox * 2));
					position10.Y += 84f;
					float scale10 = 0.87f + rotation10.Y * 0.13f;
					Vector2 origin10 = Utils.Size(texture10) * 0.5f * scale10;
					SpriteEffects effects10 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color10 = Color.White;
					color10 = Color.Lerp(color10, color10 * 0.7f, Math.Abs(rotation10.Y - 1f) * 0.5f);
					((Color)(ref color10)).A = 190;
					((DrawData)(ref data11))._002Ector(texture10, position10 - Main.screenPosition, (Rectangle?)new Rectangle(0, frameSize3 * frame3, texture10.Width, frameSize3), color10, 0f, origin10, scale10, effects10, 0f);
					drawInfo.DrawDataCache.Add(data11);
				}
			}
		}
		if (modPlayer.circuitStage > 0 && modPlayer.circuitStage <= ConduitHelmet.SetBubbleMax)
		{
			Texture2D texture11 = ModContent.GetInstance<ConduitHelmet>().OrbitTexture.Value;
			Vector2 rotation11 = modPlayer.orbitalRotation1;
			float addrotation9 = (float)Math.PI * 2f / (float)modPlayer.circuitStage;
			DrawData data12 = default(DrawData);
			for (int i11 = 0; i11 < modPlayer.circuitStage; i11++)
			{
				if (i11 > 0)
				{
					rotation11 = Utils.RotatedBy(rotation11, (double)addrotation9, default(Vector2));
				}
				if ((!Front && rotation11.Y < 0f) || (Front && rotation11.Y >= 0f))
				{
					Vector2 position11 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation11.X * ((float)((Entity)drawPlayer).width + (float)texture11.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
					position11.Y += 6f;
					float scale11 = 0.87f + rotation11.Y * 0.13f;
					Vector2 origin11 = Utils.Size(texture11) * 0.5f * scale11;
					SpriteEffects effects11 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
					Color color11 = Color.White;
					color11 = Color.Lerp(color11, color11 * 0.7f, Math.Abs(rotation11.Y - 1f) * 0.5f);
					((Color)(ref color11)).A = 190;
					((DrawData)(ref data12))._002Ector(texture11, position11 - Main.screenPosition, (Rectangle?)null, color11, 0f, origin11, scale11, effects11, 0f);
					drawInfo.DrawDataCache.Add(data12);
				}
			}
		}
		if (!modPlayer.accIncandescentAlacrityCanDrawAcc)
		{
			return;
		}
		Texture2D texture12 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/IncandescentAlacrity_Texture", (AssetRequestMode)2).Value;
		int frame4 = modPlayer.accIncandescentAlacrityFrame;
		int frameSize4 = texture12.Height / 4;
		Vector2 rotation12 = modPlayer.orbitalRotation11;
		int count = modPlayer.accIncandescentAlacrityChargeVisual;
		float addrotation10 = (float)Math.PI * 2f / (float)count;
		Color brightColor2 = Color.White;
		DrawData data13 = default(DrawData);
		for (int i12 = 0; i12 < count; i12++)
		{
			if (i12 > 0)
			{
				rotation12 = Utils.RotatedBy(rotation12, (double)addrotation10, default(Vector2));
			}
			if ((!Front && rotation12.Y < 0f) || (Front && rotation12.Y >= 0f))
			{
				Vector2 position12 = drawInfo.Position + ((Entity)drawPlayer).Size * 0.5f + new Vector2(-2f + rotation12.X * ((float)((Entity)drawPlayer).width + (float)texture12.Width * 0.3f), (float)(drawPlayer.mount.PlayerOffsetHitbox * 2));
				float scale12 = 0.87f + rotation12.Y * 0.13f;
				Vector2 origin12 = Utils.Size(texture12) * 0.5f * scale12;
				SpriteEffects effects12 = (SpriteEffects)((drawPlayer.gravDir == -1f) ? 2 : 0);
				Color color12 = Color.Lerp(brightColor2, brightColor2 * 0.7f, Math.Abs(rotation12.Y - 1f) * 0.5f);
				((DrawData)(ref data13))._002Ector(texture12, position12 - Main.screenPosition, (Rectangle?)new Rectangle(0, frameSize4 * frame4, texture12.Width, frameSize4), color12, 0f, origin12, scale12, effects12, 0f);
				data13.shader = drawPlayer.cWings;
				drawInfo.DrawDataCache.Add(data13);
			}
		}
	}
}
