using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class MovementSpeed : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 10 });
		color = new Color(110, 255, 0);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		Player player = ((ModPlayer)thoriumPlayer).Player;
		player.moveSpeed += (float)level * 0.1f;
		player.runAcceleration += (float)level * 0.05f;
	}
}
