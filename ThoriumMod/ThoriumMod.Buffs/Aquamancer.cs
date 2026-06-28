using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class Aquamancer : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		player.GetAttackSpeed(DamageClass.Magic) += 0.35f;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += 0.15f;
	}
}
