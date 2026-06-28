using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class MyceliumVeins : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetAttackSpeed(DamageClass.Throwing) += 0.1f;
	}
}
