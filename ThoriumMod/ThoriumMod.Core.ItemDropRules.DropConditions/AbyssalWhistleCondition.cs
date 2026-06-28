using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class AbyssalWhistleCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public static LocalizedText DescriptionText { get; private set; }

	public AbyssalWhistleCondition()
	{
		if (DescriptionText == null)
		{
			DescriptionText = DropConditionsHelper.GetDescriptionText(GetType().Name);
		}
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsInSimulation || info.npc.boss || !DropConditionsHelper.ValidLikeSeasonalDrop(info))
		{
			return false;
		}
		if (Main.remixWorld && SpawnInfoUtils.DontDigUpStartingIslandPosition((int)((Entity)info.player).Center.X / 16))
		{
			return false;
		}
		return info.player.ZoneUnderworldHeight;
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
