using Terraria.GameContent.ItemDropRules;

namespace ThoriumMod.Core.ItemDropRules;

public class CommonDropNotScalingWithLuckWithXRule : CommonDrop
{
	public CommonDropNotScalingWithLuckWithXRule(int itemId, int chanceDenominator, int amountDroppedMinimum, int amountDroppedMaximum, int chanceNumerator = 1)
		: base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, chanceNumerator)
	{
	}

	public override ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (info.rng.Next(base.chanceDenominator) < base.chanceNumerator)
		{
			CommonCode.DropItem(info, base.itemId, info.rng.Next(base.amountDroppedMinimum, base.amountDroppedMaximum + 1), false);
			return new ItemDropAttemptResult
			{
				State = (ItemDropAttemptResultState)2
			};
		}
		return new ItemDropAttemptResult
		{
			State = (ItemDropAttemptResultState)1
		};
	}
}
