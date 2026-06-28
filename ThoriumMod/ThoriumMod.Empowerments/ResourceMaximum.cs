using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class ResourceMaximum : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 5 });
		color = new Color(200, 25, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		Player player = ((ModPlayer)thoriumPlayer).Player;
		player.statManaMax2 += (int)((float)((ModPlayer)thoriumPlayer).Player.statManaMax * ((float)level * 0.05f));
		thoriumPlayer.throwerExhaustionMax += (int)((float)thoriumPlayer.throwerExhaustionMax * ((float)level * 0.05f));
		thoriumPlayer.bardResourceMax2 += (int)((float)thoriumPlayer.bardResourceMax * ((float)level * 0.05f));
	}
}
