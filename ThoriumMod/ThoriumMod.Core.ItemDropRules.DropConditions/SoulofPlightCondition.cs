using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class SoulofPlightCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsInSimulation)
		{
			return false;
		}
		if (((Entity)info.player).position.Y / 16f > (float)Main.UnderworldLayer)
		{
			return Conditions.SoulOfWhateverConditionCanDrop(info);
		}
		return false;
	}

	public bool CanShowItemDropInUI()
	{
		return true;
	}

	public string GetConditionDescription()
	{
		return Language.GetTextValue("Bestiary_ItemDropConditions.LivingFlames");
	}
}
