using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class FlatDamage : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level });
		color = new Color(175, 0, 0);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		((ModPlayer)thoriumPlayer).Player.GetDamage(DamageClass.Generic).Flat += level;
	}
}
