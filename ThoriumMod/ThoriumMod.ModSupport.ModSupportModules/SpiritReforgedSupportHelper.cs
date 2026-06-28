using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.ModSupport.ModSupportModules;

public static class SpiritReforgedSupportHelper
{
	/// <summary>
	/// Checks if the player has a full set of <a href="https://spiritmod.wiki.gg/wiki/Spirit_Reforged/Botanist_armor">Botanist armor</a> equipped.
	/// Its set bonus causes herb tiles to glow and drop extra items when harvested.
	/// </summary>
	/// <param name="player">The player to check.</param>
	public static bool IsPlayerBotanist(Player player)
	{
		Mod spiritReforged = default(Mod);
		if (ModLoader.TryGetMod("SpiritReforged", ref spiritReforged))
		{
			return (bool)spiritReforged.Call(new object[2] { "PlayerBotanist", player });
		}
		return false;
	}
}
