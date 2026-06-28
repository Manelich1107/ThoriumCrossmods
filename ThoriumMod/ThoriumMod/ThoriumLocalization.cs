using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;
using Terraria.ModLoader.Core;

namespace ThoriumMod;

public class ThoriumLocalization : ModSystem
{
	public const string EmptyTextKey = "Mods.ThoriumMod.Common.Empty";

	private const string ConfigsCommonCategory = "Mods.ThoriumMod.Configs.Common.";

	public const string TooltipsVanityConfigTextKey = "Mods.ThoriumMod.Configs.Common.Tooltips.Vanity";

	public const string TooltipsWeaponConfigTextKey = "Mods.ThoriumMod.Configs.Common.Tooltips.Weapon";

	public const string TooltipsWeaponNoTheConfigTextKey = "Mods.ThoriumMod.Configs.Common.Tooltips.WeaponNoThe";

	public const string TooltipsAccessoryConfigTextKey = "Mods.ThoriumMod.Configs.Common.Tooltips.Accessory";

	public const string TooltipsAccessoryNoTheConfigTextKey = "Mods.ThoriumMod.Configs.Common.Tooltips.AccessoryNoThe";

	public const string TooltipsOtherConfigTextKey = "Mods.ThoriumMod.Configs.Common.Tooltips.Other";

	public const string ItemLabelConfigTextKey = "Mods.ThoriumMod.Configs.Common.Labels.Item";

	public const string ToggleAllOnLabelConfigTextKey = "Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOn";

	public const string ToggleAllOffLabelConfigTextKey = "Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOff";

	public static LocalizedText ConcatenateText { get; private set; }

	public static LocalizedText ConcatenateNoSpaceText { get; private set; }

	public static LocalizedText TrappedChestText { get; private set; }

	public static LocalizedText EmptyText { get; private set; }

	public static LocalizedText MartyrChaliceDeathText { get; private set; }

	public static LocalizedText TheGauntletDeathText { get; private set; }

	public static LocalizedText AmmutsebaSashDeathText { get; private set; }

	public static LocalizedText ShadeMasterMaskSetDeathText { get; private set; }

	public static LocalizedText LastStandDeathText { get; private set; }

	public static LocalizedText HungeringBlossomDeathText { get; private set; }

	public static LocalizedText DestabilizedDeathText { get; private set; }

	public static LocalizedText GraveLimbDeathText { get; private set; }

	public static LocalizedText LiquefiedDeathText { get; private set; }

	public static LocalizedText GravitySurgeDeathText { get; private set; }

	public static LocalizedText TooltipsVanityConfigText { get; private set; }

	public static LocalizedText TooltipsWeaponConfigText { get; private set; }

	public static LocalizedText TooltipsWeaponNoTheConfigText { get; private set; }

	public static LocalizedText TooltipsAccessoryConfigText { get; private set; }

	public static LocalizedText TooltipsAccessoryNoTheConfigText { get; private set; }

	public static LocalizedText TooltipsOtherConfigText { get; private set; }

	public static LocalizedText ItemLabelConfigText { get; private set; }

	public static LocalizedText ToggleAllOnLabelConfigText { get; private set; }

	public static LocalizedText ToggleAllOffLabelConfigText { get; private set; }

	private static Dictionary<Type, Dictionary<string, LocalizedText>> EnumTypeToLocalizationMapping { get; set; }

	public override void OnModLoad()
	{
		LoadCommonLocalization();
		LoadDeathText();
		LoadConfigText();
		LoadEnumText();
	}

	private void LoadEnumText()
	{
		EnumTypeToLocalizationMapping = new Dictionary<Type, Dictionary<string, LocalizedText>>();
		foreach (Type type in from t in AssemblyManager.GetLoadableTypes(((ModType)this).Mod.Code)
			where t.IsEnum && t.IsDefined(typeof(LocalizeEnumAttribute), inherit: false)
			select t)
		{
			LocalizeEnumAttribute attr = (LocalizeEnumAttribute)Attribute.GetCustomAttribute(type, typeof(LocalizeEnumAttribute));
			string category = ((attr.Category == null) ? type.Name : (attr.Category + "." + type.Name));
			Dictionary<string, LocalizedText> dictionary = (EnumTypeToLocalizationMapping[type] = new Dictionary<string, LocalizedText>());
			Dictionary<string, LocalizedText> dict = dictionary;
			string[] names = Enum.GetNames(type);
			foreach (string name in names)
			{
				dict[name] = RegisterEnumText(category, name);
			}
		}
	}

	private LocalizedText RegisterEnumText(string category, string suffix)
	{
		string commonKey = category + ".";
		return ((ModType)this).Mod.GetLocalization(commonKey + suffix, (Func<string>)(() => Regex.Replace(suffix, "([A-Z])", " $1").Trim()));
	}

	public static LocalizedText GetEnumText<T>(T enumValue) where T : Enum
	{
		return EnumTypeToLocalizationMapping[typeof(T)][enumValue.ToString()];
	}

	private void LoadConfigText()
	{
		TooltipsVanityConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Tooltips.Vanity", (Func<string>)null);
		TooltipsWeaponConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Tooltips.Weapon", (Func<string>)null);
		TooltipsWeaponNoTheConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Tooltips.WeaponNoThe", (Func<string>)null);
		TooltipsAccessoryConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Tooltips.Accessory", (Func<string>)null);
		TooltipsAccessoryNoTheConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Tooltips.AccessoryNoThe", (Func<string>)null);
		TooltipsOtherConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Tooltips.Other", (Func<string>)null);
		ItemLabelConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Labels.Item", (Func<string>)null);
		ToggleAllOnLabelConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOn", (Func<string>)null);
		ToggleAllOffLabelConfigText = Language.GetOrRegister("Mods.ThoriumMod.Configs.Common.Labels.ToggleAllOff", (Func<string>)null);
		LoadDonatorVanitiesText();
	}

	private void LoadDonatorVanitiesText()
	{
		foreach (PropertyFieldWrapper fieldWrapper in ConfigManager.GetFieldsAndProperties((object)ThoriumConfigServer.Instance.donatorVanities))
		{
			ConfigManager.GetCustomAttributeFromCollectionMemberThenElementType<VanityToggleLabelArgsAttribute>(fieldWrapper.MemberInfo, fieldWrapper.Type);
			ConfigManager.GetCustomAttributeFromCollectionMemberThenElementType<VanityToggleTooltipArgsAttribute>(fieldWrapper.MemberInfo, fieldWrapper.Type);
		}
	}

	private void LoadDeathText()
	{
		MartyrChaliceDeathText = GetDeathText("MartyrChalice");
		TheGauntletDeathText = GetDeathText("TheGauntlet");
		AmmutsebaSashDeathText = GetDeathText("AmmutsebaSash");
		ShadeMasterMaskSetDeathText = GetDeathText("ShadeMasterMaskSet");
		LastStandDeathText = GetDeathText("LastStand");
		HungeringBlossomDeathText = GetDeathText("HungeringBlossom");
		DestabilizedDeathText = GetDeathText("Destabilized");
		GraveLimbDeathText = GetDeathText("GraveLimb");
		LiquefiedDeathText = GetDeathText("Liquefied");
		GravitySurgeDeathText = GetDeathText("GravitySurge");
	}

	private LocalizedText GetDeathText(string suffix)
	{
		string commonKey = "DeathText.";
		return ((ModType)this).Mod.GetLocalization(commonKey + suffix, (Func<string>)null);
	}

	private void LoadCommonLocalization()
	{
		ConcatenateText = GetCommonText("Concatenate");
		ConcatenateNoSpaceText = GetCommonText("ConcatenateNoSpace");
		TrappedChestText = GetCommonText("TrappedChest");
		EmptyText = Language.GetOrRegister("Mods.ThoriumMod.Common.Empty", (Func<string>)null);
	}

	private LocalizedText GetCommonText(string suffix)
	{
		string commonKey = "Common.";
		return ((ModType)this).Mod.GetLocalization(commonKey + suffix, (Func<string>)null);
	}
}
