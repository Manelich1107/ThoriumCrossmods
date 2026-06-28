using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class ArtilleryBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.maxTurrets++;
	}
}
