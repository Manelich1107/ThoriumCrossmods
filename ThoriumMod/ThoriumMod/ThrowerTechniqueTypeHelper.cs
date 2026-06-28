using System;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod;

public static class ThrowerTechniqueTypeHelper
{
	public static readonly string LocalizationCategory = "ThrowerTechniques";

	public static int GetCost(ThrowerTechniqueType ttType)
	{
		return ttType switch
		{
			ThrowerTechniqueType.Decoy => 2, 
			ThrowerTechniqueType.Sprint => 1, 
			ThrowerTechniqueType.HiddenBlade => 1, 
			ThrowerTechniqueType.StickyExplosive => 2, 
			ThrowerTechniqueType.MeteorStomp => 1, 
			ThrowerTechniqueType.SmokeBomb => 3, 
			ThrowerTechniqueType.SoulPulse => 2, 
			ThrowerTechniqueType.BloodLotus => 3, 
			ThrowerTechniqueType.BlindingDash => 2, 
			ThrowerTechniqueType.GravityWell => 3, 
			ThrowerTechniqueType.StonePalm => 1, 
			ThrowerTechniqueType.CobraBite => 2, 
			ThrowerTechniqueType.ShadowDance => 2, 
			ThrowerTechniqueType.ShadowClone => 3, 
			ThrowerTechniqueType.LastStand => 5, 
			ThrowerTechniqueType.AbsoluteZero => 2, 
			_ => int.MaxValue, 
		};
	}

	public static int GetDamage(ThrowerTechniqueType ttType)
	{
		return ttType switch
		{
			ThrowerTechniqueType.Decoy => 0, 
			ThrowerTechniqueType.Sprint => 0, 
			ThrowerTechniqueType.HiddenBlade => 16, 
			ThrowerTechniqueType.StickyExplosive => 28, 
			ThrowerTechniqueType.MeteorStomp => 0, 
			ThrowerTechniqueType.SmokeBomb => 0, 
			ThrowerTechniqueType.SoulPulse => 0, 
			ThrowerTechniqueType.BloodLotus => 20, 
			ThrowerTechniqueType.BlindingDash => 0, 
			ThrowerTechniqueType.GravityWell => 0, 
			ThrowerTechniqueType.StonePalm => 0, 
			ThrowerTechniqueType.CobraBite => 32, 
			ThrowerTechniqueType.ShadowDance => 0, 
			ThrowerTechniqueType.ShadowClone => 40, 
			ThrowerTechniqueType.LastStand => 0, 
			ThrowerTechniqueType.AbsoluteZero => 0, 
			_ => 0, 
		};
	}

	public static float GetKnockback(ThrowerTechniqueType ttType)
	{
		return ttType switch
		{
			ThrowerTechniqueType.Decoy => 0f, 
			ThrowerTechniqueType.Sprint => 0f, 
			ThrowerTechniqueType.HiddenBlade => 2f, 
			ThrowerTechniqueType.StickyExplosive => 1f, 
			ThrowerTechniqueType.MeteorStomp => 0f, 
			ThrowerTechniqueType.SmokeBomb => 0f, 
			ThrowerTechniqueType.SoulPulse => 0f, 
			ThrowerTechniqueType.BloodLotus => 1f, 
			ThrowerTechniqueType.BlindingDash => 0f, 
			ThrowerTechniqueType.GravityWell => 0f, 
			ThrowerTechniqueType.StonePalm => 0f, 
			ThrowerTechniqueType.CobraBite => 4f, 
			ThrowerTechniqueType.ShadowDance => 0f, 
			ThrowerTechniqueType.ShadowClone => 2f, 
			ThrowerTechniqueType.LastStand => 0f, 
			ThrowerTechniqueType.AbsoluteZero => 0f, 
			_ => 0f, 
		};
	}

	public static bool UsesTooltipBase(ThrowerTechniqueType ttType)
	{
		if (ttType == ThrowerTechniqueType.LastStand)
		{
			return false;
		}
		return true;
	}

	private static LocalizedText GetOrRegisterName(string name)
	{
		return ((Mod)ThoriumMod.mod).GetLocalization(LocalizationCategory + "." + name + ".DisplayName", (Func<string>)null);
	}

	private static LocalizedText GetOrRegisterDescription(string name)
	{
		return ((Mod)ThoriumMod.mod).GetLocalization(LocalizationCategory + "." + name + ".Description", (Func<string>)null);
	}

	public static LocalizedText GetName(ThrowerTechniqueType ttType)
	{
		return GetOrRegisterName(Enum.GetName(typeof(ThrowerTechniqueType), ttType));
	}

	public static LocalizedText GetDescription(ThrowerTechniqueType ttType)
	{
		return GetOrRegisterDescription(Enum.GetName(typeof(ThrowerTechniqueType), ttType));
	}
}
