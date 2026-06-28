using System.Collections.Generic;
using CalamityMod;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.ThrownItems;

namespace CalamityBardHealer;

public class ThrowerRogueMerge : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (!ModLoader.HasMod("RagnarokMod"))
		{
			return ModContent.GetInstance<BalanceConfig>().rogueThrowerMerge;
		}
		return false;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		ThoriumItem t = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		if ((t == null || !t.isThrower) && !(item.ModItem is TechniqueItemBase))
		{
			ModItem modItem2 = item.ModItem;
			if (modItem2 == null)
			{
				return false;
			}
			return ((ModType)modItem2).Name.StartsWith("TideTurner");
		}
		return true;
	}

	public override void SetDefaults(Item item)
	{
		if (item.DamageType == DamageClass.Throwing)
		{
			item.DamageType = (DamageClass)(object)ModContent.GetInstance<RogueDamageClass>();
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		if (!item.accessory && item.headSlot <= 0 && item.bodySlot <= 0 && item.legSlot <= 0 && !(item.ModItem is TechniqueItemBase))
		{
			return;
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Text.Contains("Thrower"))
			{
				m.Text = m.Text.Replace("Thrower", "Rogue");
			}
			else if (m.Text.Contains("Throwing"))
			{
				m.Text = m.Text.Replace("Throwing", "Rogue");
			}
			else if (m.Text.Contains("thrower"))
			{
				m.Text = m.Text.Replace("thrower", "rogue");
			}
			else if (m.Text.Contains("thrown damage") || m.Text.Contains("thrown crit") || m.Text.Contains("thrown velocity"))
			{
				m.Text = m.Text.Replace("thrown", "rogue");
			}
			else if (m.Text.Contains("throwing speed") || m.Text.Contains("throwing velocity"))
			{
				m.Text = m.Text.Replace("throwing", "rogue throwing");
			}
			else if (m.Text.Contains("throwing"))
			{
				m.Text = m.Text.Replace("throwing", "rogue");
			}
		}
	}
}
