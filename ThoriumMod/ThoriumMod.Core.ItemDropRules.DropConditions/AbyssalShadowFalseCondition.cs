using Terraria.GameContent.ItemDropRules;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class AbyssalShadowFalseCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public bool CanDrop(DropAttemptInfo info)
	{
		return !ThoriumWorld.downedForgottenOne;
	}

	public bool CanShowItemDropInUI()
	{
		return false;
	}

	public string GetConditionDescription()
	{
		return null;
	}
}
