using System;
using System.Collections.Generic;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.SharedBossLootHandler;

/// <summary>
/// This class is responsible for holding boss loot that is shared between a bosses normal mode and treasure bag (expert mode +) loot.
/// <br />Use <see cref="P:ThoriumMod.Core.Handlers.SharedBossLootHandler.SharedBossLootSystem.ByType" /> to assign it from within the NPC (indexed by NPC type), and the helper methods to retreive or directly assign them to rules/loot
/// </summary>
public class SharedBossLootSystem : ModSystem
{
	public static Dictionary<int, SharedBossLootProvider> ByType { get; private set; }

	public override void Load()
	{
		ByType = new Dictionary<int, SharedBossLootProvider>();
	}

	public override void Unload()
	{
		ByType = null;
	}

	/// <summary>
	/// Returns the rules defined through <see cref="P:ThoriumMod.Core.Handlers.SharedBossLootHandler.SharedBossLootSystem.ByType" />
	/// </summary>
	/// <param name="type">The NPC type of the boss</param>
	/// <param name="bag">true if this is accessed from a treasure bag</param>
	public static IEnumerable<IItemDropRule> GetRulesFromBoss(int type, bool bag = false)
	{
		if (ByType.TryGetValue(type, out var value))
		{
			return value.GetRules(bag);
		}
		throw new Exception($"{ContentSamples.NpcsByNetId[type]} is not registered to boss loot.");
	}

	/// <summary>
	/// Adds the rules defined through <see cref="P:ThoriumMod.Core.Handlers.SharedBossLootHandler.SharedBossLootSystem.ByType" /> to the given <paramref name="ruleToAggregateTo" />
	/// </summary>
	/// <param name="type">The NPC type of the boss</param>
	/// <param name="ruleToAggregateTo">The rule to add the rules to</param>
	/// <param name="bag">true if this is accessed from a treasure bag</param>
	public static void AggregateRulesFromBoss(int type, IItemDropRule ruleToAggregateTo, bool bag = false)
	{
		foreach (IItemDropRule rule in GetRulesFromBoss(type, bag))
		{
			Chains.OnSuccess(ruleToAggregateTo, rule, false);
		}
	}

	/// <summary>
	/// Adds the rules defined through <see cref="P:ThoriumMod.Core.Handlers.SharedBossLootHandler.SharedBossLootSystem.ByType" /> to the given <paramref name="loot" />
	/// </summary>
	/// <param name="type">The NPC type of the boss</param>
	/// <param name="loot">The rule to add the rules to</param>
	/// <param name="bag">true if this is accessed from a treasure bag</param>
	public static void AggregateRulesFromBoss(int type, ILoot loot, bool bag = false)
	{
		foreach (IItemDropRule rule in GetRulesFromBoss(type, bag))
		{
			loot.Add(rule);
		}
	}
}
