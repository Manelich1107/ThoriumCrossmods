using CalamityMod;
using Terraria.ModLoader;

namespace RagnarokMod.Utils;

public class ThoriumRogueClass : DamageClass
{
	public override bool GetPrefixInheritance(DamageClass damageClass)
	{
		return damageClass == DamageClass.Ranged;
	}

	public override bool GetEffectInheritance(DamageClass damageClass)
	{
		return (object)damageClass == ModContent.GetInstance<RogueDamageClass>() || damageClass == DamageClass.Throwing;
	}

	public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (damageClass == DamageClass.Throwing || damageClass == DamageClass.Generic || (object)damageClass == ModContent.GetInstance<RogueDamageClass>())
		{
			return StatInheritanceData.Full;
		}
		return StatInheritanceData.None;
	}
}
