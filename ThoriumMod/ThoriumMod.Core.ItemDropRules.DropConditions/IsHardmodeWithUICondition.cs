using Terraria;
using Terraria.GameContent.ItemDropRules;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class IsHardmodeWithUICondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public bool CanDrop(DropAttemptInfo info)
	{
		return Main.hardMode;
	}

	public bool CanShowItemDropInUI()
	{
		return Main.hardMode;
	}

	public string GetConditionDescription()
	{
		return null;
	}
}
