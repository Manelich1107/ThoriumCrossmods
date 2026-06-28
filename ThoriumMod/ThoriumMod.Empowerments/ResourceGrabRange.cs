using Microsoft.Xna.Framework;

namespace ThoriumMod.Empowerments;

public class ResourceGrabRange : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 3 });
		color = new Color(255, 255, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		thoriumPlayer.empowerGrabRange += (float)level * 3f;
	}
}
