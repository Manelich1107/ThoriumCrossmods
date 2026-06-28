using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod;

/// <summary>
/// Inherits effects acting upon HealerTool and HealerDamage, with only the latter contributing to use speed modifications
/// </summary>
public class HealerToolDamageHybrid : ThoriumDamageBase<HealerToolDamageHybrid>
{
	public override LocalizedText DisplayName => ((DamageClass)ThoriumDamageBase<HealerDamage>.Instance).DisplayName;

	public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if ((object)damageClass == ThoriumDamageBase<HealerTool>.Instance)
		{
			return StatInheritanceData.Full;
		}
		if ((object)damageClass == ThoriumDamageBase<HealerDamage>.Instance)
		{
			StatInheritanceData full = StatInheritanceData.Full;
			full.attackSpeedInheritance = 0f;
			return full;
		}
		return ((DamageClass)this).GetModifierInheritance(damageClass);
	}

	public override bool GetEffectInheritance(DamageClass damageClass)
	{
		if ((object)damageClass == ThoriumDamageBase<HealerDamage>.Instance || (object)damageClass == ThoriumDamageBase<HealerTool>.Instance)
		{
			return true;
		}
		return false;
	}
}
