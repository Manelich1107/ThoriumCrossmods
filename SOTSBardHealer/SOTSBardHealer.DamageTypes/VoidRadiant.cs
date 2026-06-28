using SOTS.Void;
using Terraria.ModLoader;
using ThoriumMod;

namespace SOTSBardHealer.DamageTypes;

public class VoidRadiant : DamageClass
{
	public override bool UseStandardCritCalcs => true;

	public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (damageClass == DamageClass.Generic || (object)damageClass == ModContent.GetInstance<VoidGeneric>() || (object)damageClass == ThoriumDamageBase<HealerDamage>.Instance)
		{
			return StatInheritanceData.Full;
		}
		return new StatInheritanceData(0f, 0f, 0f, 0f, 0f);
	}

	public override bool GetEffectInheritance(DamageClass damageClass)
	{
		if ((object)damageClass != ThoriumDamageBase<HealerDamage>.Instance)
		{
			return (object)damageClass == ModContent.GetInstance<VoidGeneric>();
		}
		return true;
	}
}
