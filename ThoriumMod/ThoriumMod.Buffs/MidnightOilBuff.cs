using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class MidnightOilBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.aggro -= 500;
		if (!player.setVortex)
		{
			player.shroomiteStealth = true;
			player.stealth = 0.5f;
			player.stealthTimer = 10;
		}
	}
}
