using System;
using Microsoft.Xna.Framework;

namespace ThoriumMod.Empowerments;

public class InvincibilityFrames : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { Math.Round((float)(level * 12) / 60f, 2) });
		color = new Color(0, 255, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		thoriumPlayer.longerInvince += level * 12;
	}
}
