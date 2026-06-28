using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace ThoriumRework.Buffs;

public class Inspired : ModBuff
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraPotions;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.inspirationRegenBonus += 0.1f;
	}
}
