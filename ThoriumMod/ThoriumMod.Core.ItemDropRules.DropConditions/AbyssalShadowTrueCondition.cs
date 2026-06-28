using Terraria.GameContent.ItemDropRules;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class AbyssalShadowTrueCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public bool CanDrop(DropAttemptInfo info)
	{
		return ThoriumWorld.downedForgottenOne;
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
