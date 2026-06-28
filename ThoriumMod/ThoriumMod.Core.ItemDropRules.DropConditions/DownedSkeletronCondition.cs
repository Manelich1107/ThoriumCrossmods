using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class DownedSkeletronCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public static LocalizedText DescriptionText { get; private set; }

	public DownedSkeletronCondition()
	{
		if (DescriptionText == null)
		{
			DescriptionText = DropConditionsHelper.GetDescriptionText(GetType().Name);
		}
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		return NPC.downedBoss3;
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
