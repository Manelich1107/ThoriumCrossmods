using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class CriticalStrikeChance : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 5 });
		color = new Color(250, 215, 0);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		((ModPlayer)thoriumPlayer).Player.GetCritChance(DamageClass.Generic) += level * 5;
	}
}
