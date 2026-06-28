using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Bard;

public class InspirationReachPotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().buffInspirationReachPotion = true;
	}
}
