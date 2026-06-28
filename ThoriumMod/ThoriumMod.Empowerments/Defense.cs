using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class Defense : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 4 });
		color = new Color(50, 150, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Player player = ((ModPlayer)thoriumPlayer).Player;
		player.statDefense += level * 4;
	}
}
