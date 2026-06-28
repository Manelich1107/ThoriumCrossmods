using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using ThoriumMod.Biomes.Depths;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class AquaticDepthsKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public static LocalizedText DescriptionText { get; private set; }

	public AquaticDepthsKeyCondition()
	{
		if (DescriptionText == null)
		{
			DescriptionText = DropConditionsHelper.GetDescriptionText(GetType().Name);
		}
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsInSimulation || !Main.hardMode || !DropConditionsHelper.ValidLikeSeasonalDrop(info))
		{
			return false;
		}
		return info.player.InModBiome<DepthsBiome>();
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
