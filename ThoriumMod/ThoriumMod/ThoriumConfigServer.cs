using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ThoriumConfigServer : ModConfig
{
	[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
	public class DonatorPage
	{
		/// <summary>
		/// Sets all public, settable, instanced, boolean properties of the invoked objects' type to the given value (if they are not called ToggleOn or ToggleOff)
		/// </summary>
		/// <param name="setTo">Value to set it to</param>
		protected void SetAllBoolProperties(bool setTo)
		{
			foreach (PropertyInfo item in from i in GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
				where i.PropertyType == typeof(bool) && i.GetSetMethod() != null && i.Name != "ToggleOn" && i.Name != "ToggleOff"
				select i)
			{
				item.SetValue(this, setTo);
			}
		}
	}

	[SeparatePage]
	public class DonatorAccessories : DonatorPage
	{
		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOn")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(true)]
		public bool ToggleOn
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: true);
				}
			}
		}

		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOff")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(false)]
		public bool ToggleOff
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: false);
				}
			}
		}

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("BlastShield")]
		[ItemToggleTooltipArgs("BlastShield")]
		[DefaultValue(true)]
		public bool toggleBlastShield { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("CapeoftheSurvivor")]
		[ItemToggleTooltipArgs("CapeoftheSurvivor")]
		[DefaultValue(true)]
		public bool toggleTheCapeoftheSurvivor { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("ConcussiveWarhead")]
		[ItemToggleTooltipArgs("ConcussiveWarhead")]
		[DefaultValue(true)]
		public bool toggleConcussiveWarhead { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("DrownedDoubloon")]
		[ItemToggleTooltipArgs("DrownedDoubloon")]
		[DefaultValue(true)]
		public bool toggleDrownedDoubloon { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("FragrantCorsage")]
		[ItemToggleTooltipArgs("FragrantCorsage")]
		[DefaultValue(true)]
		public bool toggleFragrantCorsage { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("FrostburnPouch")]
		[ItemToggleTooltipArgs("FrostburnPouch")]
		[DefaultValue(true)]
		public bool toggleFrostburnPouch { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("GhastlyCarapace")]
		[ItemToggleTooltipArgs("GhastlyCarapace")]
		[DefaultValue(true)]
		public bool toggleGhastlyCarapace { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("GardenersSheath")]
		[ItemToggleTooltipArgs("GardenersSheath")]
		[DefaultValue(true)]
		public bool toggleGardenersSheath { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("GutWrenchersGauntlet")]
		[ItemToggleTooltipArgs("GutWrenchersGauntlet")]
		[DefaultValue(true)]
		public bool toggleGutWrenchersGauntlet { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("HeartOfStone")]
		[ItemToggleTooltipArgs("HeartOfStone")]
		[DefaultValue(true)]
		public bool toggleHeartofStone { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("HeartOfTheJungle")]
		[ItemToggleTooltipArgs("HeartOfTheJungle")]
		[DefaultValue(true)]
		public bool toggleHeartOfTheJungle { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("HollowRing")]
		[ItemToggleTooltipArgs("HollowRing")]
		[DefaultValue(true)]
		public bool toggleHollowsRing { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("HungeringBlossom")]
		[ItemToggleTooltipArgs("HungeringBlossom")]
		[DefaultValue(true)]
		public bool toggleHungeringBlossom { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("IncandescentAlacrity")]
		[ItemToggleTooltipArgs("IncandescentAlacrity")]
		[DefaultValue(true)]
		public bool toggleIncandescentSpark { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("InfernoLordsFocus")]
		[ItemToggleTooltipArgs("InfernoLordsFocus")]
		[DefaultValue(true)]
		public bool toggleInfernoLordsFocus { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("JetBoots")]
		[ItemToggleTooltipArgs("JetBoots")]
		[DefaultValue(true)]
		public bool toggleJetBoots { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("JetstreamSheath")]
		[ItemToggleTooltipArgs("JetstreamSheath")]
		[DefaultValue(true)]
		public bool toggleJetstreamSheath { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("LifeQuartzShield")]
		[ItemToggleTooltipArgs("LifeQuartzShield")]
		[DefaultValue(true)]
		public bool toggleLifeQuartzShield { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("LihzahrdTail")]
		[ItemToggleTooltipArgs("LihzahrdTail")]
		[DefaultValue(true)]
		public bool toggleLihzahrdTail { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("LuckyRabbitsFoot")]
		[ItemToggleTooltipArgs("LuckyRabbitsFoot")]
		[DefaultValue(true)]
		public bool toggleLuckyRabbitsFoot { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("ManaInjectionKit")]
		[ItemToggleTooltipArgs("ManaInjectionKit")]
		[DefaultValue(true)]
		public bool toggleManaInjectionKit { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("MantleoftheProtector")]
		[ItemToggleTooltipArgs("MantleoftheProtector")]
		[DefaultValue(true)]
		public bool toggleMantleoftheProtector { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("MetabolicPills")]
		[ItemToggleTooltipArgs("MetabolicPills")]
		[DefaultValue(true)]
		public bool toggleMetabolicPills { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("PlagueLordFlask")]
		[ItemToggleTooltipArgs("PlagueLordFlask")]
		[DefaultValue(true)]
		public bool togglePlagueLordsFlask { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("PlasmaGenerator")]
		[ItemToggleTooltipArgs("PlasmaGenerator")]
		[DefaultValue(true)]
		public bool togglePlasmaGenerator { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("PocketFusionGenerator")]
		[ItemToggleTooltipArgs("PocketFusionGenerator")]
		[DefaultValue(true)]
		public bool togglePocketFusionGenerator { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("SacredHeart")]
		[ItemToggleTooltipArgs("SacredHeart")]
		[DefaultValue(true)]
		public bool toggleSacredHeart { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("SandshroudPouch")]
		[ItemToggleTooltipArgs("SandshroudPouch")]
		[DefaultValue(true)]
		public bool toggleSandshroudPouch { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("SandweaversTiara")]
		[ItemToggleTooltipArgs("SandweaversTiara")]
		[DefaultValue(true)]
		public bool toggleSandweaversTiara { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("SerpentShield")]
		[ItemToggleTooltipArgs("SerpentShield")]
		[DefaultValue(true)]
		public bool toggleSerpentShield { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("ShinobiSigil")]
		[ItemToggleTooltipArgs("ShinobiSigil")]
		[DefaultValue(true)]
		public bool toggleShinobiSigil { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("SubspaceWings")]
		[ItemToggleTooltipArgs("SubspaceWings")]
		[DefaultValue(true)]
		public bool toggleSubspaceWings { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("SweetVengeance")]
		[ItemToggleTooltipArgs("SweetVengeance")]
		[DefaultValue(true)]
		public bool toggleSweetVengeance { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryNoTheTooltipKey]
		[ItemToggleLabelArgs("TheNuclearOption")]
		[ItemToggleTooltipArgs("TheNuclearOption")]
		[DefaultValue(true)]
		public bool toggleTheNuclearOption { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("UpDownBalloon")]
		[ItemToggleTooltipArgs("UpDownBalloon")]
		[DefaultValue(true)]
		public bool toggleUpDownBalloon { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleAccessoryTooltipKey]
		[ItemToggleLabelArgs("YumasPendant")]
		[ItemToggleTooltipArgs("YumasPendant")]
		[DefaultValue(true)]
		public bool toggleYumasPendant { get; set; } = true;
	}

	[SeparatePage]
	public class DonatorVanities : DonatorPage
	{
		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOn")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(true)]
		public bool ToggleOn
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: true);
				}
			}
		}

		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOff")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(false)]
		public bool ToggleOff
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: false);
				}
			}
		}

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("AbyssWalkerHood")]
		[VanityToggleTooltipArgs("AbyssWalkerHood")]
		[DefaultValue(true)]
		public bool toggleAbyssalWalkerClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("BloodAstronautHelmet")]
		[VanityToggleTooltipArgs("BloodAstronautHelmet")]
		[DefaultValue(true)]
		public bool toggleBloodAstronautClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("CasualWolfMask")]
		[VanityToggleTooltipArgs("CasualWolfMask")]
		[DefaultValue(true)]
		public bool toggleCasualWolfClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("CephalopodHelmet")]
		[VanityToggleTooltipArgs("CephalopodHelmet")]
		[DefaultValue(true)]
		public bool toggleCephalopodClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[ItemToggleLabelArgs("DaawnsWig")]
		[ItemToggleTooltipArgs("DaawnsWig")]
		[DefaultValue(true)]
		public bool toggleDaawnsWig { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("DarkNexusMask")]
		[VanityToggleTooltipArgs("DarkNexusMask")]
		[DefaultValue(true)]
		public bool toggleDarkNexusClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[ItemToggleLabelArgs("DriedMask")]
		[ItemToggleTooltipArgs("DriedMask")]
		[DefaultValue(true)]
		public bool toggleDriedMask { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("ExplosiveHat")]
		[VanityToggleTooltipArgs("ExplosiveHat")]
		[DefaultValue(true)]
		public bool toggleExplosiveClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("FeralFurHead")]
		[VanityToggleTooltipArgs("FeralFurHead")]
		[DefaultValue(true)]
		public bool toggleFeralFurClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("FolvsAncientHat")]
		[VanityToggleTooltipArgs("FolvsAncientHat")]
		[DefaultValue(true)]
		public bool toggleFolvsClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("GlitchyMask")]
		[VanityToggleTooltipArgs("GlitchyMask")]
		[DefaultValue(true)]
		public bool toggleGlitchyClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("GreedyHat")]
		[VanityToggleTooltipArgs("GreedyHat")]
		[DefaultValue(true)]
		public bool toggleGreedyClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("GuardiansWig")]
		[VanityToggleTooltipArgs("GuardiansWig")]
		[DefaultValue(true)]
		public bool toggleGuardiansClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("HexingWig")]
		[VanityToggleTooltipArgs("HexingWig")]
		[DefaultValue(true)]
		public bool toggleHexingClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("HokeMask")]
		[VanityToggleTooltipArgs("HokeMask")]
		[DefaultValue(true)]
		public bool toggleHokeClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("LunaticsHood")]
		[VanityToggleTooltipArgs("LunaticsHood")]
		[DefaultValue(true)]
		public bool toggleLunaticClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("MeatShieldsWig")]
		[VanityToggleTooltipArgs("MeatShieldsWig")]
		[DefaultValue(true)]
		public bool toggleMeatShieldClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("MyrmidonCap")]
		[VanityToggleTooltipArgs("MyrmidonCap")]
		[DefaultValue(true)]
		public bool toggleMyrmidonClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("NevermoreHood")]
		[VanityToggleTooltipArgs("NevermoreHood")]
		[DefaultValue(true)]
		public bool toggleNevermoreClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("NightDragonMask")]
		[VanityToggleTooltipArgs("NightDragonMask")]
		[DefaultValue(true)]
		public bool toggleNightDragonClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("PhantomThiefWig")]
		[VanityToggleTooltipArgs("PhantomThiefWig")]
		[DefaultValue(true)]
		public bool togglePhantomThiefClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("PhantomFaceMask")]
		[VanityToggleTooltipArgs("PhantomFaceMask")]
		[DefaultValue(true)]
		public bool togglePhantomFaceClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("ProtogenMask")]
		[VanityToggleTooltipArgs("ProtogenMask")]
		[DefaultValue(true)]
		public bool toggleProtogenClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("PurifiersCap")]
		[VanityToggleTooltipArgs("PurifiersCap")]
		[DefaultValue(true)]
		public bool togglePurifiersClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("RedWolfMask")]
		[VanityToggleTooltipArgs("RedWolfMask")]
		[DefaultValue(true)]
		public bool toggleRedWolfClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("RogueRoninHeadband")]
		[VanityToggleTooltipArgs("RogueRoninHeadband")]
		[DefaultValue(true)]
		public bool toggleRogueRoninClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("StealthBandanna")]
		[VanityToggleTooltipArgs("StealthBandanna")]
		[DefaultValue(true)]
		public bool toggleStealthClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("SweetWig")]
		[VanityToggleTooltipArgs("SweetWig")]
		[DefaultValue(true)]
		public bool toggleSweetClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("TrashWig")]
		[VanityToggleTooltipArgs("TrashWig")]
		[DefaultValue(true)]
		public bool toggleTrashClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("UselessWig")]
		[VanityToggleTooltipArgs("UselessWig")]
		[DefaultValue(true)]
		public bool toggleUselessClothes { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleVanityTooltipKey]
		[VanityToggleLabelArgs("VampireHunterBandanna")]
		[VanityToggleTooltipArgs("VampireHunterBandanna")]
		[DefaultValue(true)]
		public bool toggleVampireHunterClothes { get; set; } = true;
	}

	[SeparatePage]
	public class DonatorWeapons : DonatorPage
	{
		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOn")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(true)]
		public bool ToggleOn
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: true);
				}
			}
		}

		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOff")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(false)]
		public bool ToggleOff
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: false);
				}
			}
		}

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("AeonStaff")]
		[ItemToggleTooltipArgs("AeonStaff")]
		[DefaultValue(true)]
		public bool toggleAeonStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ArsenalStaff")]
		[ItemToggleTooltipArgs("ArsenalStaff")]
		[DefaultValue(true)]
		public bool toggleArsenalStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Arthropod")]
		[ItemToggleTooltipArgs("Arthropod")]
		[DefaultValue(true)]
		public bool toggleArthropod { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BalanceBloom")]
		[ItemToggleTooltipArgs("BalanceBloom")]
		[DefaultValue(true)]
		public bool toggleBalanceBloom { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BassBooster")]
		[ItemToggleTooltipArgs("BassBooster")]
		[DefaultValue(true)]
		public bool toggleBassBooster { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BaritoneSaxophone")]
		[ItemToggleTooltipArgs("BaritoneSaxophone")]
		[DefaultValue(true)]
		public bool toggleBaritoneSaxophone { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Bellerose")]
		[ItemToggleTooltipArgs("Bellerose")]
		[DefaultValue(true)]
		public bool toggleBellerose { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BeetleBlaster")]
		[ItemToggleTooltipArgs("BeetleBlaster")]
		[DefaultValue(true)]
		public bool toggleBeetleBlaster { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BlackMIDI")]
		[ItemToggleTooltipArgs("BlackMIDI")]
		[DefaultValue(true)]
		public bool toggleBlackMIDI { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Blitzzard")]
		[ItemToggleTooltipArgs("Blitzzard")]
		[DefaultValue(true)]
		public bool toggleBlitzzard { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BloodGlory")]
		[ItemToggleTooltipArgs("BloodGlory")]
		[DefaultValue(true)]
		public bool toggleBloodGlory { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BloodDrinker")]
		[ItemToggleTooltipArgs("BloodDrinker")]
		[DefaultValue(true)]
		public bool toggleBloodDrinker { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BloodyHighClaws")]
		[ItemToggleTooltipArgs("BloodyHighClaws")]
		[DefaultValue(true)]
		public bool toggleBloodyHighClaw { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BloodyPaganStaff")]
		[ItemToggleTooltipArgs("BloodyPaganStaff")]
		[DefaultValue(true)]
		public bool toggleBloodyPaganStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BloodyWand")]
		[ItemToggleTooltipArgs("BloodyWand")]
		[DefaultValue(true)]
		public bool toggleBloodyWand { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BowofLight")]
		[ItemToggleTooltipArgs("BowofLight")]
		[DefaultValue(true)]
		public bool toggleBowofLight { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Brinefang")]
		[ItemToggleTooltipArgs("Brinefang")]
		[DefaultValue(true)]
		public bool toggleBrinefang { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("BuffaloLauncher")]
		[ItemToggleTooltipArgs("BuffaloLauncher")]
		[DefaultValue(true)]
		public bool toggleBuffaloLauncher { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CallofCthulhu")]
		[ItemToggleTooltipArgs("CallofCthulhu")]
		[DefaultValue(true)]
		public bool toggleCallofCthulhu { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CatsEyeGreatStaff")]
		[ItemToggleTooltipArgs("CatsEyeGreatStaff")]
		[DefaultValue(true)]
		public bool toggleCatsEyeGreatStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ChargedSplasher")]
		[ItemToggleTooltipArgs("ChargedSplasher")]
		[DefaultValue(true)]
		public bool toggleChargedSplasher { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CharonsBeacon")]
		[ItemToggleTooltipArgs("CharonsBeacon")]
		[DefaultValue(true)]
		public bool toggleCharonsBeacon { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ClericsCross")]
		[ItemToggleTooltipArgs("ClericsCross")]
		[DefaultValue(true)]
		public bool toggleClericsCross { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ClimbersIceAxe")]
		[ItemToggleTooltipArgs("ClimbersIceAxe")]
		[DefaultValue(true)]
		public bool toggleClimbersIceAxe { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CorrodlingStaff")]
		[ItemToggleTooltipArgs("CorrodlingStaff")]
		[DefaultValue(true)]
		public bool toggleCorrodlingStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CosmicDagger")]
		[ItemToggleTooltipArgs("CosmicDagger")]
		[DefaultValue(true)]
		public bool toggleCosmicDagger { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CosmicFluxStaff")]
		[ItemToggleTooltipArgs("CosmicFluxStaff")]
		[DefaultValue(true)]
		public bool toggleCosmicFluxStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("CupidString")]
		[ItemToggleTooltipArgs("CupidString")]
		[DefaultValue(true)]
		public bool toggleCupidString { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("DarkFlame")]
		[ItemToggleTooltipArgs("DarkFlame")]
		[DefaultValue(true)]
		public bool toggleDarkFlame { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("DarkGrip")]
		[ItemToggleTooltipArgs("DarkGrip")]
		[DefaultValue(true)]
		public bool toggleDarkGrip { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("DecayingSorrow")]
		[ItemToggleTooltipArgs("DecayingSorrow")]
		[DefaultValue(true)]
		public bool toggleDecayingSorrow { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("DMR")]
		[ItemToggleTooltipArgs("DMR")]
		[DefaultValue(true)]
		public bool toggleDMR { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("DraconicMagmaStaff")]
		[ItemToggleTooltipArgs("DraconicMagmaStaff")]
		[DefaultValue(true)]
		public bool toggleDraconicMagmaStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("EclipseFang")]
		[ItemToggleTooltipArgs("EclipseFang")]
		[DefaultValue(true)]
		public bool toggleEclipseFang { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("EmperorsWill")]
		[ItemToggleTooltipArgs("EmperorsWill")]
		[DefaultValue(true)]
		public bool toggleEmperorsWill { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("EruptingFlare")]
		[ItemToggleTooltipArgs("EruptingFlare")]
		[DefaultValue(true)]
		public bool toggleEruptingFlare { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("EssenceofFlame")]
		[ItemToggleTooltipArgs("EssenceofFlame")]
		[DefaultValue(true)]
		public bool toggleEssenceofFlame { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("EyeofOdin")]
		[ItemToggleTooltipArgs("EyeofOdin")]
		[DefaultValue(true)]
		public bool toggleEyeofOdin { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("FireAxe")]
		[ItemToggleTooltipArgs("FireAxe")]
		[DefaultValue(true)]
		public bool toggleFireAxe { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("FriendlyFireStaff")]
		[ItemToggleTooltipArgs("FriendlyFireStaff")]
		[DefaultValue(true)]
		public bool toggleFriendlyFireStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GeomancersBrush")]
		[ItemToggleTooltipArgs("GeomancersBrush")]
		[DefaultValue(true)]
		public bool toggleGeomancersBrush { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GelGlove")]
		[ItemToggleTooltipArgs("GelGlove")]
		[DefaultValue(true)]
		public bool toggleGelGlove { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GoldenLocks")]
		[ItemToggleTooltipArgs("GoldenLocks")]
		[DefaultValue(true)]
		public bool toggleBlazingGold { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GolemsGaze")]
		[ItemToggleTooltipArgs("GolemsGaze")]
		[DefaultValue(true)]
		public bool toggleGolemsGaze { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GreedfulGurdy")]
		[ItemToggleTooltipArgs("GreedfulGurdy")]
		[DefaultValue(true)]
		public bool toggleGreedfulGurdy { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GrimFlayer")]
		[ItemToggleTooltipArgs("GrimFlayer")]
		[DefaultValue(true)]
		public bool toggleGrimFlayer { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("GuiltyPleasure")]
		[ItemToggleTooltipArgs("GuiltyPleasure")]
		[DefaultValue(true)]
		public bool toggleGuiltyPleasure { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Heartstriker")]
		[ItemToggleTooltipArgs("Heartstriker")]
		[DefaultValue(true)]
		public bool toggleAmphibiousWhip { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("HeavensGate")]
		[ItemToggleTooltipArgs("HeavensGate")]
		[DefaultValue(true)]
		public bool toggleHeavensGate { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("HellfireMinigun")]
		[ItemToggleTooltipArgs("HellfireMinigun")]
		[DefaultValue(true)]
		public bool toggleHellfireMinigun { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Hippocraticrossbow")]
		[ItemToggleTooltipArgs("Hippocraticrossbow")]
		[DefaultValue(true)]
		public bool toggleHippocraticrossbow { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("HolyHammer")]
		[ItemToggleTooltipArgs("HolyHammer")]
		[DefaultValue(true)]
		public bool toggleHolyHammer { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("HydroPump")]
		[ItemToggleTooltipArgs("HydroPump")]
		[DefaultValue(true)]
		public bool toggleHydroPump { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("InfernalAnimator")]
		[ItemToggleTooltipArgs("InfernalAnimator")]
		[DefaultValue(true)]
		public bool toggleInfernalAnimator { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("IdolsMicrophone")]
		[ItemToggleTooltipArgs("IdolsMicrophone")]
		[DefaultValue(true)]
		public bool toggleIdolsMicrophone { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Kinetoscythe")]
		[ItemToggleTooltipArgs("Kinetoscythe")]
		[DefaultValue(true)]
		public bool toggleKinetoscythe { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("LadyLight")]
		[ItemToggleTooltipArgs("LadyLight")]
		[DefaultValue(true)]
		public bool toggleLadysLight { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("LaunchJumper")]
		[ItemToggleTooltipArgs("LaunchJumper")]
		[DefaultValue(true)]
		public bool toggleLaunchJumper { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Legacy")]
		[ItemToggleTooltipArgs("Legacy")]
		[DefaultValue(true)]
		public bool toggleLegacy { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("LifeQuartzClaymore")]
		[ItemToggleTooltipArgs("LifeQuartzClaymore")]
		[DefaultValue(true)]
		public bool toggleLifeQuartzClaymore { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("LightningStaff")]
		[ItemToggleTooltipArgs("LightningStaff")]
		[DefaultValue(true)]
		public bool toggleLightningStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("LingeringWill")]
		[ItemToggleTooltipArgs("LingeringWill")]
		[DefaultValue(true)]
		public bool toggleLingeringWill { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("LittleRed")]
		[ItemToggleTooltipArgs("LittleRed")]
		[DefaultValue(true)]
		public bool toggleLittleRed { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ManHacker")]
		[ItemToggleTooltipArgs("ManHacker")]
		[DefaultValue(true)]
		public bool toggleManHacker { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("MantisCane")]
		[ItemToggleTooltipArgs("MantisCane")]
		[DefaultValue(true)]
		public bool toggleMantisCane { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("MastersLibram")]
		[ItemToggleTooltipArgs("MastersLibram")]
		[DefaultValue(true)]
		public bool toggleMastersLibram { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("MidasGavel")]
		[ItemToggleTooltipArgs("MidasGavel")]
		[DefaultValue(true)]
		public bool toggleMidasGavel { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("MineralLauncher")]
		[ItemToggleTooltipArgs("MineralLauncher")]
		[DefaultValue(true)]
		public bool toggleMineralLauncher { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Moonlight")]
		[ItemToggleTooltipArgs("Moonlight")]
		[DefaultValue(true)]
		public bool toggleMoonlight { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("NebulaReflection")]
		[ItemToggleTooltipArgs("NebulaReflection")]
		[DefaultValue(true)]
		public bool toggleNebulasReflection { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("NightStaff")]
		[ItemToggleTooltipArgs("NightStaff")]
		[DefaultValue(true)]
		public bool toggleNightStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("OnemanQuartet")]
		[ItemToggleTooltipArgs("OnemanQuartet")]
		[DefaultValue(true)]
		public bool toggleOnemanQuartet { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("NorthernLight")]
		[ItemToggleTooltipArgs("NorthernLight")]
		[DefaultValue(true)]
		public bool toggleNorthernLight { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("NovaRifle")]
		[ItemToggleTooltipArgs("NovaRifle")]
		[DefaultValue(true)]
		public bool toggleNovaRifle { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ObsidianStaff")]
		[ItemToggleTooltipArgs("ObsidianStaff")]
		[DefaultValue(true)]
		public bool toggleObsidianStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("OmegaBlaster")]
		[ItemToggleTooltipArgs("OmegaBlaster")]
		[DefaultValue(true)]
		public bool toggleOmegaBlaster { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Omniwrench")]
		[ItemToggleTooltipArgs("Omniwrench")]
		[DefaultValue(true)]
		public bool toggleOmniwrench { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PhantomCamera")]
		[ItemToggleTooltipArgs("PhantomCamera")]
		[DefaultValue(true)]
		public bool togglePhantomCamera { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PhantomArmCannon")]
		[ItemToggleTooltipArgs("PhantomArmCannon")]
		[DefaultValue(true)]
		public bool togglePhantomCannon { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PillPopper")]
		[ItemToggleTooltipArgs("PillPopper")]
		[DefaultValue(true)]
		public bool togglePillPopper { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PlasmaStaff")]
		[ItemToggleTooltipArgs("PlasmaStaff")]
		[DefaultValue(true)]
		public bool togglePlasmaStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PLG")]
		[ItemToggleTooltipArgs("PLG")]
		[DefaultValue(true)]
		public bool togglePLG8999 { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PollenPike")]
		[ItemToggleTooltipArgs("PollenPike")]
		[DefaultValue(true)]
		public bool togglePollenPike { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PortableWintergatan")]
		[ItemToggleTooltipArgs("PortableWintergatan")]
		[DefaultValue(true)]
		public bool togglePortableWintergatan { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("PrehistoricAmberStaff")]
		[ItemToggleTooltipArgs("PrehistoricAmberStaff")]
		[DefaultValue(true)]
		public bool togglePrehistoricAmberStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("QuakeGauntlet")]
		[ItemToggleTooltipArgs("QuakeGauntlet")]
		[DefaultValue(true)]
		public bool toggleQuakeGauntlet { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("QuasarsFlare")]
		[ItemToggleTooltipArgs("QuasarsFlare")]
		[DefaultValue(true)]
		public bool toggleQuasarsFlare { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Razorlash")]
		[ItemToggleTooltipArgs("Razorlash")]
		[DefaultValue(true)]
		public bool toggleRazorlash { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ResonatorsArm")]
		[ItemToggleTooltipArgs("ResonatorsArm")]
		[DefaultValue(true)]
		public bool toggleResonatorsArm { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("RifleSpear")]
		[ItemToggleTooltipArgs("RifleSpear")]
		[DefaultValue(true)]
		public bool toggleRifleSpear { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("RudeWand")]
		[ItemToggleTooltipArgs("RudeWand")]
		[DefaultValue(true)]
		public bool toggleRudeWand { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Saba")]
		[ItemToggleTooltipArgs("Saba")]
		[DefaultValue(true)]
		public bool toggleSaba { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ScytheofUndoing")]
		[ItemToggleTooltipArgs("ScytheofUndoing")]
		[DefaultValue(true)]
		public bool toggleScytheofUndoing { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ShadowFlareBow")]
		[ItemToggleTooltipArgs("ShadowFlareBow")]
		[DefaultValue(true)]
		public bool toggleShadowFlareBow { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ShadowOrbStaff")]
		[ItemToggleTooltipArgs("ShadowOrbStaff")]
		[DefaultValue(true)]
		public bool toggleShadowOrbStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Shockbuster")]
		[ItemToggleTooltipArgs("Shockbuster")]
		[DefaultValue(true)]
		public bool toggleShockbuster { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ShusWrath")]
		[ItemToggleTooltipArgs("ShusWrath")]
		[DefaultValue(true)]
		public bool toggleShusWrath { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Skadoosh")]
		[ItemToggleTooltipArgs("Skadoosh")]
		[DefaultValue(true)]
		public bool toggleSkadoosh { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SmitingHammer")]
		[ItemToggleTooltipArgs("SmitingHammer")]
		[DefaultValue(true)]
		public bool toggleSmitingHammer { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SnarkyGun")]
		[ItemToggleTooltipArgs("SnarkyGun")]
		[DefaultValue(true)]
		public bool toggleSnarkyGun { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SnowWhite")]
		[ItemToggleTooltipArgs("SnowWhite")]
		[DefaultValue(true)]
		public bool toggleSnowWhite { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SoulReaver")]
		[ItemToggleTooltipArgs("SoulReaver")]
		[DefaultValue(true)]
		public bool toggleSoulReaver { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Spearmint")]
		[ItemToggleTooltipArgs("Spearmint")]
		[DefaultValue(true)]
		public bool toggleSpearmint { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SpiritBreaker")]
		[ItemToggleTooltipArgs("SpiritBreaker")]
		[DefaultValue(true)]
		public bool toggleSpiritBreaker { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("StaticProd")]
		[ItemToggleTooltipArgs("StaticProd")]
		[DefaultValue(true)]
		public bool toggleStaticProd { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SteamgunnerController")]
		[ItemToggleTooltipArgs("SteamgunnerController")]
		[DefaultValue(true)]
		public bool toggleSteamgunnerController { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("StellarRod")]
		[ItemToggleTooltipArgs("StellarRod")]
		[DefaultValue(true)]
		public bool toggleStellarRod { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("StellarSystem")]
		[ItemToggleTooltipArgs("StellarSystem")]
		[DefaultValue(true)]
		public bool toggleStellarSystem { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("StrangeSkull")]
		[ItemToggleTooltipArgs("StrangeSkull")]
		[DefaultValue(true)]
		public bool toggleStrangeSkull { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("StrawberryHeart")]
		[ItemToggleTooltipArgs("StrawberryHeart")]
		[DefaultValue(true)]
		public bool toggleStrawberryHeart { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SuperPlasmaCannon")]
		[ItemToggleTooltipArgs("SuperPlasmaCannon")]
		[DefaultValue(true)]
		public bool toggleSuperPlasmaCannon { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("SupersonicBomber")]
		[ItemToggleTooltipArgs("SupersonicBomber")]
		[DefaultValue(true)]
		public bool toggleSupersonicBomber { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("TeleologicImposition")]
		[ItemToggleTooltipArgs("TeleologicImposition")]
		[DefaultValue(true)]
		public bool toggleTeleologicImposition { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("TerrariansLastKnife")]
		[ItemToggleTooltipArgs("TerrariansLastKnife")]
		[DefaultValue(true)]
		public bool toggleTerrariansLastKnife { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Teslanator")]
		[ItemToggleTooltipArgs("Teslanator")]
		[DefaultValue(true)]
		public bool toggleTeslanator { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponNoTheTooltipKey]
		[ItemToggleLabelArgs("TheBopper")]
		[ItemToggleTooltipArgs("TheBopper")]
		[DefaultValue(true)]
		public bool toggleTheBopper { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponNoTheTooltipKey]
		[ItemToggleLabelArgs("TheDigester")]
		[ItemToggleTooltipArgs("TheDigester")]
		[DefaultValue(true)]
		public bool toggleTheDigester { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponNoTheTooltipKey]
		[ItemToggleLabelArgs("TheMassacre")]
		[ItemToggleTooltipArgs("TheMassacre")]
		[DefaultValue(true)]
		public bool toggleTheMassacre { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponNoTheTooltipKey]
		[ItemToggleLabelArgs("TheWhirlpool")]
		[ItemToggleTooltipArgs("TheWhirlpool")]
		[DefaultValue(true)]
		public bool toggleTheWhirlpool { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Thunderstruck")]
		[ItemToggleTooltipArgs("Thunderstruck")]
		[DefaultValue(true)]
		public bool toggleThunderstruck { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("TurtleDrum")]
		[ItemToggleTooltipArgs("TurtleDrum")]
		[DefaultValue(true)]
		public bool toggleTurtleDrums { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("UmbraBlaster")]
		[ItemToggleTooltipArgs("UmbraBlaster")]
		[DefaultValue(true)]
		public bool toggleRedFragmentBlaster { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("UselessStaff")]
		[ItemToggleTooltipArgs("UselessStaff")]
		[DefaultValue(true)]
		public bool toggleUselessStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ValkyrieBlade")]
		[ItemToggleTooltipArgs("ValkyrieBlade")]
		[DefaultValue(true)]
		public bool toggleValkyrieBlade { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("ViciousMockery")]
		[ItemToggleTooltipArgs("ViciousMockery")]
		[DefaultValue(true)]
		public bool toggleViciousMockery { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("WondrousWand")]
		[ItemToggleTooltipArgs("WondrousWand")]
		[DefaultValue(true)]
		public bool togglePrismaticSpray { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("WyvernSlayer")]
		[ItemToggleTooltipArgs("WyvernSlayer")]
		[DefaultValue(true)]
		public bool toggleWyvernSlayer { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("YarnBall")]
		[ItemToggleTooltipArgs("YarnBall")]
		[DefaultValue(true)]
		public bool toggleYarnBall { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleWeaponTooltipKey]
		[ItemToggleLabelArgs("Zunpet")]
		[ItemToggleTooltipArgs("Zunpet")]
		[DefaultValue(true)]
		public bool toggleZunpet { get; set; } = true;
	}

	[SeparatePage]
	public class DonatorOther : DonatorPage
	{
		public const string SmoothWoodNameKey = "SmoothWoodBlockAndWall";

		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOn")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(true)]
		public bool ToggleOn
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: true);
				}
			}
		}

		[LabelKey("$Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOff")]
		[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
		[JsonIgnore]
		[ShowDespiteJsonIgnore]
		[DefaultValue(false)]
		public bool ToggleOff
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					SetAllBoolProperties(setTo: false);
				}
			}
		}

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("AbyssalWhistle")]
		[ItemToggleTooltipArgs("AbyssalWhistle")]
		[DefaultValue(true)]
		public bool toggleAbyssalWhistle { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("AirStrikeShield")]
		[ItemToggleTooltipArgs("AirStrikeShield")]
		[DefaultValue(true)]
		public bool toggleAirStrikeShield { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("AmmutsebaSash")]
		[ItemToggleTooltipArgs("AmmutsebaSash")]
		[DefaultValue(true)]
		public bool toggleAmmutsebaSash { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("AromaticBiscuit")]
		[ItemToggleTooltipArgs("AromaticBiscuit")]
		[DefaultValue(true)]
		public bool toggleAromaticBiscuit { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("BalloonBall")]
		[ItemToggleTooltipArgs("BalloonBall")]
		[DefaultValue(true)]
		public bool toggleBalloonBall { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("BathtubCart")]
		[ItemToggleTooltipArgs("BathtubCart")]
		[DefaultValue(true)]
		public bool toggleBathtubCart { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("BioPod")]
		[ItemToggleTooltipArgs("BioPod")]
		[DefaultValue(true)]
		public bool toggleBioPod { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("BirdFeederGrounded")]
		[ItemToggleTooltipArgs("BirdFeederGrounded")]
		[DefaultValue(true)]
		public bool toggleBirdFeeder { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("CellReconstructor")]
		[ItemToggleTooltipArgs("CellReconstructor")]
		[DefaultValue(true)]
		public bool toggleCellReconstructor { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ChaoticMarble")]
		[ItemToggleTooltipArgs("ChaoticMarble")]
		[DefaultValue(true)]
		public bool toggleChaoticMarble { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ChiLantern")]
		[ItemToggleTooltipArgs("ChiLantern")]
		[DefaultValue(true)]
		public bool toggleChiLantern { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ChristmasCenter")]
		[ItemToggleTooltipArgs("ChristmasCenter")]
		[DefaultValue(true)]
		public bool toggleHolidaysGreeting { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("CrystalWish")]
		[ItemToggleTooltipArgs("CrystalWish")]
		[DefaultValue(true)]
		public bool toggleCrystalWish { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("DarkGate")]
		[ItemToggleTooltipArgs("DarkGate")]
		[DefaultValue(true)]
		public bool toggleDarkGate { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("DelectableNut")]
		[ItemToggleTooltipArgs("DelectableNut")]
		[DefaultValue(true)]
		public bool toggleDelectableNut { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("DemosGuidanceItem")]
		[ItemToggleTooltipArgs("DemosGuidanceItem")]
		[DefaultValue(true)]
		public bool toggleDemosGuidance { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("DreamMegaphone")]
		[ItemToggleTooltipArgs("DreamMegaphone")]
		[DefaultValue(true)]
		public bool toggleDreamMegaphone { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("EnergyCatalyst")]
		[ItemToggleTooltipArgs("EnergyCatalyst")]
		[DefaultValue(true)]
		public bool toggleEnergyCatalyst { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("EmptyWormholePotion")]
		[ItemToggleTooltipArgs("EmptyWormholePotion")]
		[DefaultValue(true)]
		public bool toggleEmptyWormholePotion { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ExoticMynaEgg")]
		[ItemToggleTooltipArgs("ExoticMynaEgg")]
		[DefaultValue(true)]
		public bool toggleExoticMynaEgg { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("Experiment3")]
		[ItemToggleTooltipArgs("Experiment3")]
		[DefaultValue(true)]
		public bool toggleExperiment3 { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("FlanPlatter")]
		[ItemToggleTooltipArgs("FlanPlatter")]
		[DefaultValue(true)]
		public bool toggleFlanPlatter { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("FragmentedRune")]
		[ItemToggleTooltipArgs("FragmentedRune")]
		[DefaultValue(true)]
		public bool toggleFragmentedRune { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("FreshPickle")]
		[ItemToggleTooltipArgs("FreshPickle")]
		[DefaultValue(true)]
		public bool toggleFreshPickle { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("FrozenTiara")]
		[ItemToggleTooltipArgs("FrozenTiara")]
		[DefaultValue(true)]
		public bool toggleFrozenTiara { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GhostPulseArrow")]
		[ItemToggleTooltipArgs("GhostPulseArrow")]
		[DefaultValue(true)]
		public bool toggleGhostPulseArrow { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GarlicBread")]
		[ItemToggleTooltipArgs("GarlicBread")]
		[DefaultValue(true)]
		public bool toggleGarlicBread { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GrayDPaintingItem")]
		[ItemToggleTooltipArgs("GrayDPaintingItem")]
		[DefaultValue(true)]
		public bool toggleGrayDPainting { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GreedyMagnet")]
		[ItemToggleTooltipArgs("GreedyMagnet")]
		[DefaultValue(true)]
		public bool toggleGreedyMagnet { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GreenFirefly")]
		[ItemToggleTooltipArgs("GreenFirefly")]
		[DefaultValue(true)]
		public bool toggleGreenFirefly { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GuidesFinalGift")]
		[ItemToggleTooltipArgs("GuidesFinalGift")]
		[DefaultValue(true)]
		public bool toggleGuidesFinalGift { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("GuildsStaff")]
		[ItemToggleTooltipArgs("GuildsStaff")]
		[DefaultValue(true)]
		public bool toggleGuildsStaff { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("HalloweenCenter")]
		[ItemToggleTooltipArgs("HalloweenCenter")]
		[DefaultValue(true)]
		public bool toggleHalloweenSpirit { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("HappyHomeToken")]
		[ItemToggleTooltipArgs("HappyHomeToken")]
		[DefaultValue(true)]
		public bool toggleHappyHomeToken { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("JewellersWallGrip")]
		[ItemToggleTooltipArgs("JewellersWallGrip")]
		[DefaultValue(true)]
		public bool toggleJewelersWallGrip { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("KineticPotion")]
		[ItemToggleTooltipArgs("KineticPotion")]
		[DefaultValue(true)]
		public bool toggleKineticPotion { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("McBrimWedges")]
		[ItemToggleTooltipArgs("McBrimWedges")]
		[DefaultValue(true)]
		public bool toggleMcBrimFries { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("MediumRareSteak")]
		[ItemToggleTooltipArgs("MediumRareSteak")]
		[DefaultValue(true)]
		public bool toggleMediumRareSteak { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ModelGun")]
		[ItemToggleTooltipArgs("ModelGun")]
		[DefaultValue(true)]
		public bool toggleModelGun { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("MoleCrate")]
		[ItemToggleTooltipArgs("MoleCrate")]
		[DefaultValue(true)]
		public bool toggleMoleCrate { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("OtherworldlyRune")]
		[ItemToggleTooltipArgs("OtherworldlyRune")]
		[DefaultValue(true)]
		public bool toggleOtherworldlyRune { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("PinkSlimeEgg")]
		[ItemToggleTooltipArgs("PinkSlimeEgg")]
		[DefaultValue(true)]
		public bool togglePinkSlimeEgg { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ProofAvarice")]
		[ItemToggleTooltipArgs("ProofAvarice")]
		[DefaultValue(true)]
		public bool toggleProofofAvarice { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("RichLeaf")]
		[ItemToggleTooltipArgs("RichLeaf")]
		[DefaultValue(true)]
		public bool toggleRichLeaf { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("RocketCart")]
		[ItemToggleTooltipArgs("RocketCart")]
		[DefaultValue(true)]
		public bool toggleRocketCart { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SimpleBroom")]
		[ItemToggleTooltipArgs("SimpleBroom")]
		[DefaultValue(true)]
		public bool toggleSimpleBroom { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SmoothWood", "SmoothWoodBlockAndWall")]
		[ItemToggleTooltipArgs("SmoothWoodBlockAndWall")]
		[DefaultValue(true)]
		public bool toggleSmoothWood { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SoulAnchor")]
		[ItemToggleTooltipArgs("SoulAnchor")]
		[DefaultValue(true)]
		public bool toggleSoulAnchor { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SuperAnvil")]
		[ItemToggleTooltipArgs("SuperAnvil")]
		[DefaultValue(true)]
		public bool toggleSuperAnvil { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SpectralFang")]
		[ItemToggleTooltipArgs("SpectralFang")]
		[DefaultValue(true)]
		public bool toggleSpectralFang { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SubterraneanBulb")]
		[ItemToggleTooltipArgs("SubterraneanBulb")]
		[DefaultValue(true)]
		public bool toggleSubterraneanBulb { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("SweetBeet")]
		[ItemToggleTooltipArgs("SweetBeet")]
		[DefaultValue(true)]
		public bool toggleSweetBeet { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("TortleScute")]
		[ItemToggleTooltipArgs("TortleScute")]
		[DefaultValue(true)]
		public bool toggleTortleScute { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("ValhallasDescent")]
		[ItemToggleTooltipArgs("ValhallasDescent")]
		[DefaultValue(true)]
		public bool toggleValhallasDescent { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("VampirePickaxe")]
		[ItemToggleTooltipArgs("VampirePickaxe")]
		[DefaultValue(true)]
		public bool toggleVampirePickaxe { get; set; } = true;

		[ItemToggleLabelKey]
		[ItemToggleOtherTooltipKey]
		[ItemToggleLabelArgs("WishingGlass")]
		[ItemToggleTooltipArgs("WishingGlass")]
		[DefaultValue(true)]
		public bool toggleChaosMirror { get; set; } = true;
	}

	public static ThoriumConfigServer Instance;

	[Header("DonatorItemToggles")]
	[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
	[BackgroundColor(0, 128, 128, 255)]
	public DonatorAccessories donatorAccessories = new DonatorAccessories();

	[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
	[BackgroundColor(0, 128, 128, 255)]
	public DonatorVanities donatorVanities = new DonatorVanities();

	[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
	[BackgroundColor(0, 128, 128, 255)]
	public DonatorWeapons donatorWeapons = new DonatorWeapons();

	[TooltipKey("$Mods.ThoriumMod.Common.Empty")]
	[BackgroundColor(0, 128, 128, 255)]
	public DonatorOther donatorOther = new DonatorOther();

	public override ConfigScope Mode => (ConfigScope)0;

	public static bool IsPlayerLocalServerOwner(int whoAmI)
	{
		if (Main.netMode == 1)
		{
			return Netplay.Connection.Socket.GetRemoteAddress().IsLocalHost();
		}
		return NetMessage.DoesPlayerSlotCountAsAHost(whoAmI);
	}

	public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
	{
		if (Main.netMode == 0)
		{
			return true;
		}
		if (!IsPlayerLocalServerOwner(whoAmI))
		{
			message = NetworkText.FromKey("tModLoader.ModConfigRejectChangesNotHost", Array.Empty<object>());
			return false;
		}
		return ((ModConfig)this).AcceptClientChanges(pendingConfig, whoAmI, ref message);
	}
}
