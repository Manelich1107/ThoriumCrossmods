using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class AquaticAbility : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 25 });
		color = new Color(75, 255, 200);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Player player = ((ModPlayer)thoriumPlayer).Player;
		if (((Entity)player).wet)
		{
			player.moveSpeed += (float)level * 0.1f;
			player.maxRunSpeed += (float)level * 0.3f;
		}
		player.breathEffectiveness += 0.25f * (float)level;
	}
}
