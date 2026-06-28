using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class EmpowermentProlongation : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { (double)level * 0.5 + 0.5 });
		color = new Color(200, 255, 255);
	}

	public override void ModifyApplication(ThoriumPlayer target, ref byte level, ref short duration, ref short delay)
	{
		duration = 0;
		delay = 120;
		short timeBonus = (short)(level * 30 + 30);
		foreach (EmpowermentTimer empTimer in target.Empowerments.Timers.Values)
		{
			if (empTimer.level > 0 && empTimer.timer > 0)
			{
				empTimer.timer += timeBonus;
			}
		}
		if (((Entity)((ModPlayer)target).Player).whoAmI == Main.myPlayer)
		{
			target.bardBuffReceivedDuration += timeBonus;
		}
	}
}
