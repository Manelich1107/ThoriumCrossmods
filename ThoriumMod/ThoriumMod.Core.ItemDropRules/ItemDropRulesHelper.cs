using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace ThoriumMod.Core.ItemDropRules;

public static class ItemDropRulesHelper
{
	/// <summary>
	/// Adds the <paramref name="rules" /> to <paramref name="loot" /> directly if <paramref name="dummy" /> is false, otherwise wraps it around a <see cref="T:Terraria.GameContent.ItemDropRules.Conditions.NeverTrue" />, then adds it
	/// </summary>
	public static void AddRulesPotentiallyDummy(this ILoot loot, IItemDropRule[] rules, bool dummy)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		IItemDropRule[] array;
		if (!dummy)
		{
			array = rules;
			foreach (IItemDropRule rule in array)
			{
				loot.Add(rule);
			}
			return;
		}
		LeadingConditionRule dummyRule = new LeadingConditionRule((IItemDropRuleCondition)new NeverTrue());
		array = rules;
		foreach (IItemDropRule rule2 in array)
		{
			Chains.OnSuccess((IItemDropRule)(object)dummyRule, rule2, false);
		}
		loot.Add((IItemDropRule)(object)dummyRule);
	}
}
