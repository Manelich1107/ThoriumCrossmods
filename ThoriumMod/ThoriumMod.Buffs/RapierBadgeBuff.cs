using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class RapierBadgeBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetCritChance(DamageClass.Melee) += 100f;
		player.GetAttackSpeed(DamageClass.Melee) += 0.2f;
	}
}
