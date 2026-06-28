using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace ThoriumRework.Prefixes;

public class Careless : ModPrefix
{
	public override PrefixCategory Category => (PrefixCategory)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraPrefixes;
	}

	public override float RollChance(Item item)
	{
		return 1f;
	}

	public override bool CanRoll(Item item)
	{
		ModItem modItem = item.ModItem;
		return ((ThoriumItem)(((modItem is ThoriumItem) ? modItem : null)?)).isHealer ?? false;
	}

	public override void Apply(Item item)
	{
		ModItem modItem = item.ModItem;
		ThoriumItem healer = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		if (healer != null)
		{
			healer.radiantLifeCost += 2;
		}
	}

	public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
	{
		damageMult -= 0.1f;
		critBonus += 7;
		useTimeMult -= 0.2f;
		((ModPrefix)this).SetStats(ref damageMult, ref knockbackMult, ref useTimeMult, ref scaleMult, ref shootSpeedMult, ref manaMult, ref critBonus);
	}

	public override void ModifyValue(ref float valueMult)
	{
		valueMult *= 0.9f;
	}

	public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		return (IEnumerable<TooltipLine>)(object)new TooltipLine[1]
		{
			new TooltipLine(((ModType)this).Mod, "RadiantLifeCostModifier", Language.GetTextValue("Mods.ThoriumRework.Prefixes." + ((ModType)this).Name + ".Description"))
			{
				IsModifier = true,
				IsModifierBad = true
			}
		};
	}
}
