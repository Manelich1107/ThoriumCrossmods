using Microsoft.Xna.Framework;

namespace ThoriumMod.Empowerments;

public class ResourceConsumptionChance : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 5 });
		color = new Color(255, 125, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		thoriumPlayer.ammoConsume += (float)level * 0.05f;
		thoriumPlayer.throwConsume += (float)level * 0.05f;
		thoriumPlayer.manaConsume += (float)level * 0.05f;
		thoriumPlayer.inspirationConsume += (float)level * 0.05f;
	}
}
