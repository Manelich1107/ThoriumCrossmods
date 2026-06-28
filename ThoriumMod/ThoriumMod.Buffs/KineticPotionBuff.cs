using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class KineticPotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.dashType = 1;
	}
}
