using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class FlightTime : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 10 });
		color = new Color(0, 220, 20);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		Player player = ((ModPlayer)thoriumPlayer).Player;
		if (player.wingTimeMax > 0)
		{
			player.wingTimeMax += (int)((double)player.wingTimeMax * ((double)level * 0.1));
		}
	}
}
