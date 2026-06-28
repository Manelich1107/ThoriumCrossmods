using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class AttackSpeed : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 3 });
		color = new Color(255, 135, 40);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		((ModPlayer)thoriumPlayer).Player.GetAttackSpeed(DamageClass.Generic) += (float)level * 0.03f;
	}
}
