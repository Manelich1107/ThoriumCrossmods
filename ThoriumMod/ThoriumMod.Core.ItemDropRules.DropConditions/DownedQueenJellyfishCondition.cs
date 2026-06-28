using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class DownedQueenJellyfishCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public static LocalizedText DescriptionText { get; private set; }

	public DownedQueenJellyfishCondition()
	{
		if (DescriptionText == null)
		{
			DescriptionText = DropConditionsHelper.GetDescriptionText(GetType().Name);
		}
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		return ThoriumWorld.downedQueenJellyfish;
	}

	public bool CanShowItemDropInUI()
	{
		return true;
	}

	public string GetConditionDescription()
	{
		return ((object)DescriptionText).ToString();
	}
}
