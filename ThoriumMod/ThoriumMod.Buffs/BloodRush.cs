using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class BloodRush : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.pickSpeed -= 0.15f;
		player.moveSpeed += 0.15f;
	}
}
