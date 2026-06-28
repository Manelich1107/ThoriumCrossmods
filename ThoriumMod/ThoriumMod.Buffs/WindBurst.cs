using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class WindBurst : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().pickSpeed += 0.15f;
		player.GetThoriumPlayer().axeSpeed += 0.15f;
		player.GetThoriumPlayer().hammerSpeed += 0.15f;
		player.GetThoriumPlayer().windBurst = true;
	}
}
