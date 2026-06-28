using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class AquaAffinity : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.ignoreWater = true;
		if (((Entity)player).wet)
		{
			player.moveSpeed += 0.1f;
			player.runAcceleration += 0.08f;
		}
	}
}
