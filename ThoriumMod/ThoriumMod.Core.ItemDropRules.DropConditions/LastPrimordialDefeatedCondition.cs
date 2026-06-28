using Terraria;
using Terraria.GameContent.ItemDropRules;
using ThoriumMod.NPCs.BossThePrimordials;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class LastPrimordialDefeatedCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		NPC npc = info.npc;
		if (info.IsInSimulation || !(npc.ModNPC is PrimordialBase primordial))
		{
			return false;
		}
		if (!NPC.AnyNPCs(primordial.SecondType))
		{
			return !NPC.AnyNPCs(primordial.ThirdType);
		}
		return false;
	}

	public bool CanShowItemDropInUI()
	{
		return true;
	}

	public string GetConditionDescription()
	{
		return null;
	}
}
