using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class JellyBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.lifeRegen += 5;
		player.GetThoriumPlayer().buffJelly = true;
	}
}
