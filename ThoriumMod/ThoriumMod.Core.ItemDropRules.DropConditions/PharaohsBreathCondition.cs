using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using ThoriumMod.Biomes.Depths;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class PharaohsBreathCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public static LocalizedText DescriptionText { get; private set; }

	public PharaohsBreathCondition()
	{
		if (DescriptionText == null)
		{
			DescriptionText = DropConditionsHelper.GetDescriptionText(GetType().Name);
		}
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Player player = info.player;
		if (info.IsInSimulation || !Main.hardMode || (!player.ZoneDesert && !player.ZoneUndergroundDesert) || player.ZoneBeach || info.npc.boss || !DropConditionsHelper.ValidLikeSeasonalDrop(info) || player.InModBiome<DepthsBiome>())
		{
			return false;
		}
		return true;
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
