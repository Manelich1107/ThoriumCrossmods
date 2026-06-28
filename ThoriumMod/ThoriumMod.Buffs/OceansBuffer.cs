using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class OceansBuffer : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().buffOceansBuffer = true;
	}
}
