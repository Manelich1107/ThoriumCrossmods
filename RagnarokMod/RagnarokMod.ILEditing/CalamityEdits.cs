using System;
using System.Reflection;
using CalamityMod;
using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.ILEditing;

public class CalamityEdits : ModSystem
{
	private static Mod Calamity = ModLoader.GetMod("CalamityMod");

	private static Assembly calamityAssembly = ((object)Calamity).GetType().Assembly;

	private static Type community = null;

	private static MethodInfo communitycalculatepower = null;

	private static ILHook community_hook = null;

	private static Mod Thorium => ModLoader.GetMod("ThoriumMod");

	public override void OnModLoad()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (Main.netMode == 1)
		{
			return;
		}
		bool loadCaught = false;
		while (!loadCaught)
		{
			if (Calamity == null)
			{
				continue;
			}
			Type[] types = calamityAssembly.GetTypes();
			foreach (Type type in types)
			{
				if (type.Name == "TheCommunity")
				{
					community = type;
				}
			}
			communitycalculatepower = community.GetMethod("CalculatePower", BindingFlags.Static | BindingFlags.NonPublic);
			community_hook = new ILHook((MethodBase)communitycalculatepower, new Manipulator(tweakTheCommunity));
			community_hook.Apply();
			loadCaught = true;
			break;
		}
	}

	public override void OnModUnload()
	{
		if (Calamity != null)
		{
			community_hook.Dispose();
		}
	}

	private void tweakTheCommunity(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		c.Emit(OpCodes.Call, (MethodBase)typeof(CalamityEdits).GetMethod("calculateCommunityPowerLerp", BindingFlags.Static | BindingFlags.Public));
		c.Emit(OpCodes.Ret);
	}

	public static int getBossSlayCount()
	{
		return Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "TheGrandThunderBird" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "QueenJellyfish" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "Viscount" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "GraniteEnergyStorm" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "BuriedChampion" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "StarScouter" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "BoreanStrider" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "FallenBeholder" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "Lich" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "ForgottenOne" })) + Utils.ToInt((bool)Thorium.Call(new object[2] { "GetDownedBoss", "ThePrimordials" })) + Utils.ToInt(NPC.downedSlimeKing) + Utils.ToInt(DownedBossSystem.downedDesertScourge) + Utils.ToInt(NPC.downedBoss1) + Utils.ToInt(DownedBossSystem.downedCrabulon) + Utils.ToInt(NPC.downedBoss2) + Utils.ToInt(DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator) + Utils.ToInt(NPC.downedQueenBee) + Utils.ToInt(NPC.downedBoss3) + Utils.ToInt(NPC.downedDeerclops) + Utils.ToInt(DownedBossSystem.downedSlimeGod) + Utils.ToInt(Main.hardMode) + Utils.ToInt(NPC.downedQueenSlime) + Utils.ToInt(DownedBossSystem.downedCryogen) + Utils.ToInt(NPC.downedMechBoss1) + Utils.ToInt(DownedBossSystem.downedAquaticScourge) + Utils.ToInt(NPC.downedMechBoss2) + Utils.ToInt(DownedBossSystem.downedBrimstoneElemental) + Utils.ToInt(NPC.downedMechBoss3) + Utils.ToInt(DownedBossSystem.downedCalamitasClone) + Utils.ToInt(NPC.downedPlantBoss) + Utils.ToInt(DownedBossSystem.downedLeviathan) + Utils.ToInt(DownedBossSystem.downedAstrumAureus) + Utils.ToInt(NPC.downedGolemBoss) + Utils.ToInt(DownedBossSystem.downedPlaguebringer) + Utils.ToInt(NPC.downedFishron) + Utils.ToInt(NPC.downedEmpressOfLight) + Utils.ToInt(DownedBossSystem.downedRavager) + Utils.ToInt(NPC.downedAncientCultist) + Utils.ToInt(DownedBossSystem.downedAstrumDeus) + Utils.ToInt(NPC.downedMoonlord) + Utils.ToInt(DownedBossSystem.downedGuardians) + Utils.ToInt(DownedBossSystem.downedDragonfolly) + Utils.ToInt(DownedBossSystem.downedProvidence) + Utils.ToInt(DownedBossSystem.downedCeaselessVoid) + Utils.ToInt(DownedBossSystem.downedStormWeaver) + Utils.ToInt(DownedBossSystem.downedSignus) + Utils.ToInt(DownedBossSystem.downedPolterghast) + Utils.ToInt(DownedBossSystem.downedBoomerDuke) + Utils.ToInt(DownedBossSystem.downedDoG) + Utils.ToInt(DownedBossSystem.downedYharon) + Utils.ToInt(DownedBossSystem.downedExoMechs) + Utils.ToInt(DownedBossSystem.downedCalamitas);
	}

	public static bool checkNewBossSlay(int oldcount)
	{
		int count = getBossSlayCount();
		if (count > oldcount)
		{
			return true;
		}
		return false;
	}

	public static float calculateCommunityPower()
	{
		int downedbosscount = getBossSlayCount();
		return (float)downedbosscount / 53f;
	}

	public static int calculateCommunityPowerKillsOnly()
	{
		return (int)(calculateCommunityPower() * 100f);
	}

	public static float calculateCommunityPowerLerp()
	{
		float result = calculateCommunityPower();
		return MathHelper.Lerp(0.05f, 0.2f, result);
	}
}
