using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Contracts;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration;

namespace ThoriumMod;

public static class ThoriumConditions
{
	public static readonly string CommonKey = "Conditions.";

	public static readonly Condition DonatorItemToggledSteamBattery = new Condition(GetConditionText("DonatorItemToggledSteamBattery"), (Func<bool>)(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTeslanator || ThoriumConfigServer.Instance.donatorWeapons.toggleShockbuster || ThoriumConfigServer.Instance.donatorWeapons.toggleLittleRed || ThoriumConfigServer.Instance.donatorWeapons.toggleSnowWhite || ThoriumConfigServer.Instance.donatorWeapons.toggleBlazingGold));

	public static readonly Condition DownedQueenJellyfish = new Condition(GetConditionText("DownedQueenJellyfish"), (Func<bool>)(() => ThoriumWorld.downedQueenJellyfish));

	public static readonly Condition DownedViscount = new Condition(GetConditionText("DownedViscount"), (Func<bool>)(() => ThoriumWorld.downedViscount));

	public static readonly Condition DownedBuriedChampion = new Condition(GetConditionText("DownedBuriedChampion"), (Func<bool>)(() => ThoriumWorld.downedBuriedChampion));

	public static readonly Condition DownedStarScouter = new Condition(GetConditionText("DownedStarScouter"), (Func<bool>)(() => ThoriumWorld.downedStarScouter));

	public static readonly Condition DownedBoreanStrider = new Condition(GetConditionText("DownedBoreanStrider"), (Func<bool>)(() => ThoriumWorld.downedBoreanStrider));

	public static readonly Condition DownedFallenBeholder = new Condition(GetConditionText("DownedFallenBeholder"), (Func<bool>)(() => ThoriumWorld.downedFallenBeholder));

	public static readonly Condition DownedLich = new Condition(GetConditionText("DownedLich"), (Func<bool>)(() => ThoriumWorld.downedLich));

	public static readonly Condition DownedForgottenOne = new Condition(GetConditionText("DownedForgottenOne"), (Func<bool>)(() => ThoriumWorld.downedForgottenOne));

	public static readonly Condition DownedPatchWerk = new Condition(GetConditionText("DownedPatchWerk"), (Func<bool>)(() => ThoriumWorld.downedPatchWerk));

	public static readonly Condition DownedCorpseBloom = new Condition(GetConditionText("DownedCorpseBloom"), (Func<bool>)(() => ThoriumWorld.downedBloom));

	public static readonly Condition DownedIllusionist = new Condition(GetConditionText("DownedIllusionist"), (Func<bool>)(() => ThoriumWorld.downedIllusionist));

	public static readonly Condition DownedOgre = new Condition(GetConditionText("DownedOgre"), (Func<bool>)(() => ThoriumWorld.downedOgre));

	public static readonly Condition FirstHalfOfDayCondition = new Condition(GetConditionText("FirstHalfOfDayCondition"), (Func<bool>)(() => Main.IsItDay() && Main.time < 27000.0));

	public static readonly Condition SecondHalfOfDayCondition = new Condition(GetConditionText("SecondHalfOfDayCondition"), (Func<bool>)(() => Main.IsItDay() && Main.time >= 27000.0));

	public static readonly Condition CrawdadCannotSpawn = new Condition(GetConditionText("CrawdadCannotSpawn"), (Func<bool>)(() => !NPCHelper.CanCrawdadShellySalamanderSpawn(494)));

	public static readonly Condition SalamanderCannotSpawn = new Condition(GetConditionText("SalamanderCannotSpawn"), (Func<bool>)(() => !NPCHelper.CanCrawdadShellySalamanderSpawn(498)));

	public static readonly Condition GiantShellyCannotSpawn = new Condition(GetConditionText("GiantShellyCannotSpawn"), (Func<bool>)(() => !NPCHelper.CanCrawdadShellySalamanderSpawn(496)));

	public static readonly Condition NotInMasterMode = new Condition(GetConditionText("NotInMasterMode"), (Func<bool>)(() => !Main.masterMode));

	public static readonly Condition WorldHasBloodAltar = new Condition(GetConditionText("WorldHasBloodAltar"), (Func<bool>)(() => WorldGenerationSystem.HasAltar));

	public static readonly Condition WorldHasNoBloodAltarOrDownedViscount = new Condition(GetConditionText("WorldHasNoBloodAltarOrDownedViscount"), (Func<bool>)(() => !WorldGenerationSystem.HasAltar || ThoriumWorld.downedViscount));

	public static readonly Condition WorldIsCrimsonOrHardmode = new Condition(GetConditionText("WorldIsCrimsonOrHardmode"), (Func<bool>)(() => WorldGen.crimson || Main.hardMode));

	public static readonly Condition WorldIsCorruptionOrHardmode = new Condition(GetConditionText("WorldIsCorruptionOrHardmode"), (Func<bool>)(() => !WorldGen.crimson || Main.hardMode));

	public static readonly Condition HalloweenNotChristmas = new Condition(GetConditionText("HalloweenNotChristmas"), (Func<bool>)(() => Main.halloween && !Main.xMas));

	public static readonly Condition DummyRecipeCondition = new Condition(GetConditionText("DummyRecipeCondition"), (Func<bool>)(() => false));

	public static LocalizedText GetConditionText(string name)
	{
		return ((Mod)ThoriumMod.mod).GetLocalization(CommonKey + name, (Func<string>)null);
	}

	public static Condition DonatorItemToggled(Func<bool> toggle)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new Condition(GetConditionText("DonatorItemToggled"), toggle);
	}

	public static Condition HasInspiration(int minInspiration)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		return new Condition(GetConditionText("HasInspiration").WithFormatArgs(new object[1] { minInspiration }), (Func<bool>)(() => Main.LocalPlayer.GetThoriumPlayer().bardResourceMax >= minInspiration));
	}

	public static Condition BestiaryFilledPercent(int percent)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		return new Condition(Language.GetText("Conditions.BestiaryPercentage").WithFormatArgs(new object[1] { percent }), (Func<bool>)delegate
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			BestiaryUnlockProgressReport bestiaryProgressReport = Main.GetBestiaryProgressReport();
			return ((BestiaryUnlockProgressReport)(ref bestiaryProgressReport)).CompletionPercent >= (float)percent / 100f;
		});
	}

	public static Condition CompletedCookRecipe(int cookRecipeId, int cookRecipeReq)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		return new Condition(GetConditionText("CompletedCookRecipe"), (Func<bool>)(() => cookRecipeId switch
		{
			1 => ThoriumWorld.cook1 >= cookRecipeReq, 
			2 => ThoriumWorld.cook2 >= cookRecipeReq, 
			3 => ThoriumWorld.cook3 >= cookRecipeReq, 
			4 => ThoriumWorld.cook4 >= cookRecipeReq, 
			5 => ThoriumWorld.cook5 >= cookRecipeReq, 
			6 => ThoriumWorld.cook6 >= cookRecipeReq, 
			7 => ThoriumWorld.cook7 >= cookRecipeReq, 
			8 => ThoriumWorld.cook8 >= cookRecipeReq, 
			9 => ThoriumWorld.cook9 >= cookRecipeReq, 
			10 => ThoriumWorld.cook10 >= cookRecipeReq, 
			11 => ThoriumWorld.cook11 >= cookRecipeReq, 
			12 => ThoriumWorld.cook12 >= cookRecipeReq, 
			13 => ThoriumWorld.cook13 >= cookRecipeReq, 
			14 => ThoriumWorld.cook14 >= cookRecipeReq, 
			15 => ThoriumWorld.cook15 >= cookRecipeReq, 
			16 => ThoriumWorld.cook16 >= cookRecipeReq, 
			17 => ThoriumWorld.cook17 >= cookRecipeReq, 
			_ => false, 
		}));
	}

	public static Condition BiomeCondition(List<Func<bool>> conditions, List<string> textBiomesIn, List<string> textBiomesNotIn)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new Condition(GetBiomeConditionDescription(textBiomesIn, textBiomesNotIn), (Func<bool>)delegate
		{
			foreach (Func<bool> condition in conditions)
			{
				if (!condition())
				{
					return false;
				}
			}
			return true;
		});
	}

	private static LocalizedText GetBiomeConditionDescription(List<string> textBiomesIn, List<string> textBiomesNotIn)
	{
		List<string> parts = new List<string>();
		if (textBiomesIn.Count > 0)
		{
			IEnumerable<string> localizedIn = textBiomesIn.Select((string key) => Language.GetTextValue("Map.Biome." + key));
			string joinedIn = string.Join(", ", localizedIn);
			parts.Add("in " + joinedIn + " biome");
		}
		if (textBiomesNotIn.Count > 0)
		{
			IEnumerable<string> localizedNotIn = textBiomesNotIn.Select((string key) => Language.GetTextValue("Map.Biome." + key));
			string joinedNotIn = string.Join(", ", localizedNotIn);
			parts.Add("not in " + joinedNotIn);
		}
		string final = string.Join(", and ", parts);
		return GetConditionText("BiomeCondition").WithFormatArgs(new object[1] { final });
	}

	public static Condition CompletedMonsterContract(MonsterContract contract)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		return new Condition(GetConditionText("CompletedMonsterContract").WithFormatArgs(new object[1] { contract.Title }), (Func<bool>)(() => contract.IsCompleted));
	}
}
