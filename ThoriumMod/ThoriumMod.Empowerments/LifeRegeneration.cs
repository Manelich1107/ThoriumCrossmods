using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class LifeRegeneration : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level });
		color = new Color(175, 175, 175);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		Player player = ((ModPlayer)thoriumPlayer).Player;
		player.lifeRegen += level;
		player.lifeRegenTime += (float)(level * 4);
	}
}
