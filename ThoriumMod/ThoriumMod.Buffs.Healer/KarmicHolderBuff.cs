using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class KarmicHolderBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().karmicHolderTimer = 10;
	}
}
