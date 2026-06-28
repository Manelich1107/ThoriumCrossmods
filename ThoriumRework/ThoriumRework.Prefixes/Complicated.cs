using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Prefixes.BardPrefixes;

namespace ThoriumRework.Prefixes;

public class Complicated : BardPrefix
{
	public Complicated()
		: base(1f, 1f, 1f, 0, 0)
	{
	}

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraPrefixes;
	}

	public override bool CanRoll(Item item)
	{
		if (((BardPrefix)this).CanRoll(item))
		{
			return item.ModItem is BigInstrumentItemBase;
		}
		return false;
	}

	public override void ModifyValue(ref float valueMult)
	{
		((BardPrefix)this).ModifyValue(ref valueMult);
		valueMult *= 0.975f;
	}

	public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		return (IEnumerable<TooltipLine>)(object)new TooltipLine[1]
		{
			new TooltipLine(((ModType)this).Mod, "TimerSpeedModifier", Language.GetTextValue("Mods.ThoriumRework.Prefixes." + ((ModType)this).Name + ".Description"))
			{
				IsModifier = true,
				IsModifierBad = true
			}
		};
	}
}
