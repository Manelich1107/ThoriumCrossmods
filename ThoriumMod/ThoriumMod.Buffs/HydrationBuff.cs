using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class HydrationBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().techRechargeBonus = 30;
		player.GetThoriumPlayer().throwerExhaustionRegenBonus += 0.25f;
	}
}
