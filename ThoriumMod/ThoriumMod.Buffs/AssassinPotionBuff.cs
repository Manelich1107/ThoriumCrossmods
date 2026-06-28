using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class AssassinPotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().assassinThrower = true;
	}
}
