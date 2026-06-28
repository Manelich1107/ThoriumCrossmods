using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class JumpHeight : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level });
		color = new Color(175, 255, 25);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		Player player = ((ModPlayer)thoriumPlayer).Player;
		player.jumpSpeedBoost += (float)level * 0.6f;
	}
}
