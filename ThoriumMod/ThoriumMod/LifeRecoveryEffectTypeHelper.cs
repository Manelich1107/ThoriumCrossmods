using System.Collections.Generic;
using Terraria;
using ThoriumMod.Items.HealerItems;

namespace ThoriumMod;

public static class LifeRecoveryEffectTypeHelper
{
	/// <summary>
	/// Updates the life recovery type timer and applies the increases on the given player.
	/// Returns true if this type runs out.
	/// </summary>
	/// <param name="thoriumPlayer">The player</param>
	/// <param name="lrType">The life recovery type</param>
	/// <param name="time">The timer to decrement</param>
	/// <param name="lifeRecovery">The life recovery</param>
	public static bool UpdateSingleEffect(ThoriumPlayer thoriumPlayer, LifeRecoveryEffectType lrType, Ref<short> time, ref int lifeRecovery)
	{
		time.Value--;
		switch (lrType)
		{
		case LifeRecoveryEffectType.AuraStaff:
			lifeRecovery += 4;
			break;
		case LifeRecoveryEffectType.AloeLeaf:
			lifeRecovery += AloeLeaf.LifeRecovery;
			break;
		case LifeRecoveryEffectType.Generic:
			lifeRecovery += 2;
			break;
		case LifeRecoveryEffectType.MedicalBag:
			lifeRecovery += MedicalBag.LifeRecovery;
			break;
		case LifeRecoveryEffectType.EqualizerBase:
			lifeRecovery += Equalizer.LifeRecovery;
			break;
		case LifeRecoveryEffectType.Equalizer:
			lifeRecovery += Equalizer.ExtraLifeRecovery;
			break;
		case LifeRecoveryEffectType.Petal:
			lifeRecovery += 2;
			break;
		case LifeRecoveryEffectType.CellReconstructor:
			lifeRecovery += 8;
			break;
		}
		return time.Value <= 0;
	}

	/// <summary>
	/// Updates all timer based life recovery effects
	/// </summary>
	/// <param name="thoriumPlayer">The thorium player</param>
	/// <param name="displayBuff">If the buff should be displayed (atleast one effect)</param>
	public static void HandleLifeRecoveryEffects(ThoriumPlayer thoriumPlayer, ref bool displayBuff)
	{
		Dictionary<LifeRecoveryEffectType, Ref<short>> timers = thoriumPlayer.LifeRecoveryEffectTimers;
		List<LifeRecoveryEffectType> toRemove = new List<LifeRecoveryEffectType>();
		int lifeRecovery = thoriumPlayer.lifeRecovery;
		short highestTime = 0;
		foreach (KeyValuePair<LifeRecoveryEffectType, Ref<short>> pair in timers)
		{
			displayBuff = true;
			LifeRecoveryEffectType lrType = pair.Key;
			Ref<short> time = pair.Value;
			if (time.Value > highestTime)
			{
				highestTime = time.Value;
			}
			if (UpdateSingleEffect(thoriumPlayer, lrType, time, ref lifeRecovery))
			{
				toRemove.Add(lrType);
			}
		}
		thoriumPlayer.lifeRecovery = lifeRecovery;
		thoriumPlayer.lifeRecoveryHighestDuration = highestTime;
		foreach (LifeRecoveryEffectType lrType2 in toRemove)
		{
			timers.Remove(lrType2);
		}
		toRemove.Clear();
		Dictionary<LifeRecoveryEffectType, Ref<byte>> spamTimers = thoriumPlayer.LifeRecoveryEffectSpamTimers;
		foreach (KeyValuePair<LifeRecoveryEffectType, Ref<byte>> pair2 in spamTimers)
		{
			LifeRecoveryEffectType lrType3 = pair2.Key;
			Ref<byte> value = pair2.Value;
			value.Value--;
			if (value.Value == 0)
			{
				toRemove.Add(lrType3);
			}
		}
		foreach (LifeRecoveryEffectType lrType4 in toRemove)
		{
			spamTimers.Remove(lrType4);
		}
	}
}
