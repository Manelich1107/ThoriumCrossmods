using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class LichSetBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetAttackSpeed(DamageClass.Throwing) += 0.2f;
		player.moveSpeed += 0.2f;
		player.runAcceleration += 0.08f;
		player.jumpSpeedBoost += 0.3f;
	}
}
