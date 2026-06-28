using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Prefixes.BardPrefixes;

namespace ThoriumRework.Prefixes;

public class Favored : BardPrefix
{
	public Favored()
		: base(1.05f, 1.05f, 0.95f, 1, 1)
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
		valueMult *= 1.025f;
	}

	public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		return ((BardPrefix)this).GetTooltipLines(item).Concat((IEnumerable<TooltipLine>)(object)new TooltipLine[1]
		{
			new TooltipLine(((ModType)this).Mod, "TimerSpeedModifier", Language.GetTextValue("Mods.ThoriumRework.Prefixes." + ((ModType)this).Name + ".Description"))
			{
				IsModifier = true
			}
		});
	}
}
