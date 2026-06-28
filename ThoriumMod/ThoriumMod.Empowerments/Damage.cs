using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Empowerments;

public class Damage : Empowerment
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void GetCombatText(ThoriumPlayer thoriumPlayer, int level, ref string text, ref Color color)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		text = EmpowermentLoader.GetTooltip(base.EmpowermentType).Format(new object[1] { level * 5 });
		color = new Color(255, 0, 0);
	}

	public override void Update(ThoriumPlayer thoriumPlayer, int level)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref ((ModPlayer)thoriumPlayer).Player.GetDamage(DamageClass.Generic);
		damage += (float)level * 0.05f;
	}
}
