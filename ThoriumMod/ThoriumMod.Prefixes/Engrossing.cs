using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Prefixes;

[LegacyName(new string[] { "EmpDuration" })]
public class Engrossing : ModPrefix
{
	public static readonly int EmpowermentDurationBonusSeconds = 2;

	public override PrefixCategory Category => (PrefixCategory)4;

	public static LocalizedText TooltipText { get; private set; }

	public override void SetStaticDefaults()
	{
		TooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Tooltip", (Func<string>)null);
	}

	public override void ModifyValue(ref float valueMult)
	{
		valueMult *= 1.1f;
	}

	public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
	{
		int durationBonus = EmpowermentDurationBonusSeconds;
		bool bad = durationBonus < 0;
		yield return new TooltipLine(((ModType)this).Mod, ((ModType)this).Name + "Tooltip", (bad ? "-" : "+") + TooltipText.Format(new object[1] { durationBonus }))
		{
			IsModifier = true,
			IsModifierBad = bad
		};
	}
}
