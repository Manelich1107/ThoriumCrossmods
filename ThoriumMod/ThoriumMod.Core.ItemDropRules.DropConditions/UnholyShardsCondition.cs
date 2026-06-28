using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public class UnholyShardsCondition : IItemDropRuleCondition, IProvideItemConditionDescription
{
	public static LocalizedText DescriptionText { get; private set; }

	public UnholyShardsCondition()
	{
		if (DescriptionText == null)
		{
			DescriptionText = DropConditionsHelper.GetDescriptionText(GetType().Name);
		}
	}

	public bool CanDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsInSimulation || Main.dayTime || !Main.bloodMoon || info.npc.boss || !DropConditionsHelper.ValidLikeSeasonalDrop(info))
		{
			return false;
		}
		if (!((double)(((Entity)info.player).position.Y / 16f) < Main.worldSurface))
		{
			if (Main.remixWorld && (double)(((Entity)info.player).position.Y / 16f) > Main.rockLayer - 20.0)
			{
				return SpawnInfoUtils.DontDigUpStartingIslandPosition((int)((Entity)info.player).Center.X / 16);
			}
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
