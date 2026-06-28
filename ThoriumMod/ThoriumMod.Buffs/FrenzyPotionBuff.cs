using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class FrenzyPotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetAttackSpeed(DamageClass.Generic) += 0.08f;
	}
}
