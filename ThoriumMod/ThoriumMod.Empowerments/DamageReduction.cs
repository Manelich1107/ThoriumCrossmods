using Microsoft.Xna.Framework;

namespace ThoriumMod.Empowerments;

public class DamageReduction : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 3 });
		color = new Color(50, 75, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		thoriumPlayer.thoriumEndurance += (float)level * 0.03f;
	}
}
