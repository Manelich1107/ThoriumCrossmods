using Terraria.ModLoader;

namespace ThoriumMod;

public class TrueDamage : ThoriumDamageBase<TrueDamage>
{
	public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return StatInheritanceData.None;
	}
}
