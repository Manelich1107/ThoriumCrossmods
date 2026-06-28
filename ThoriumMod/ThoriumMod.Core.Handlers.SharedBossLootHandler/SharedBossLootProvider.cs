using System.Collections.Generic;
using Terraria.GameContent.ItemDropRules;

namespace ThoriumMod.Core.Handlers.SharedBossLootHandler;

/// <summary>
/// Rules provided here are not gated behind expert check, that will be handled individually through <see cref="P:ThoriumMod.Core.Handlers.SharedBossLootHandler.SharedBossLootProvider.RulesFunc" /> and retreived using <see cref="M:ThoriumMod.Core.Handlers.SharedBossLootHandler.SharedBossLootProvider.GetRules(System.Boolean)" />.
/// <br />Only specify loot that is shared between both bag and NPC, don't include trophy, pet, relic etc here
/// </summary>
public class SharedBossLootProvider
{
	public delegate IEnumerable<IItemDropRule> GetRulesDelegate(bool bag);

	public GetRulesDelegate RulesFunc { get; init; }

	public SharedBossLootProvider(GetRulesDelegate rulesFunc)
	{
		RulesFunc = rulesFunc;
	}

	public IEnumerable<IItemDropRule> GetRules(bool bag = false)
	{
		return RulesFunc(bag);
	}
}
