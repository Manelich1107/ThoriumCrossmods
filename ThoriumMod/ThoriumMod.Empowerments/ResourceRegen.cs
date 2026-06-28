using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class ResourceRegen : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 5 });
		color = new Color(125, 75, 255);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		Player player = ((ModPlayer)thoriumPlayer).Player;
		player.manaRegenBonus += level * 2;
		player.manaRegenDelayBonus += (float)level;
		thoriumPlayer.inspirationRegenBonus += (float)level * 0.05f;
		thoriumPlayer.throwerExhaustionRegenBonus += (float)level * 0.05f;
	}
}
