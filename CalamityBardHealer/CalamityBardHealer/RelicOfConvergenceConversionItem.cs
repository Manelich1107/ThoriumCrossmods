using System.Collections.Generic;
using CalamityMod.Items.Tools;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace CalamityBardHealer;

public class RelicOfConvergenceConversionItem : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		return item.ModItem is RelicOfConvergence;
	}

	public override void SetStaticDefaults()
	{
		RelicOfConvergence.HealValue = 100;
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		foreach (TooltipLine m in tooltips)
		{
			if (m.Text.Contains("100"))
			{
				m.Text = m.Text.Replace("100", (100 + PlayerHelper.GetThoriumPlayer(Main.LocalPlayer).healBonus).ToString());
			}
			else if (m.Text.Contains("50%"))
			{
				m.Text = m.Text + "\n" + Language.GetTextValue("Mods.CalamityBardHealer.ItemDescriptions.RelicOfConvergence");
			}
		}
	}

	public override void SetDefaults(Item item)
	{
		item.StatsModifiedBy.Add(((ModType)this).Mod);
	}
}
