using Terraria;
using Terraria.GameContent.ItemDropRules;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class MimicCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsInSimulation || !Main.hardMode)
		{
			return false;
		}
		return !info.npc.GetThoriumGlobalNPC().noMedalDrop;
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
