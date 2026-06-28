using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.ModSupport.ModSupportModules;

public static class NewBeginningsSupportHelper
{
	public static bool PlayerHasOrigin(Player player, string originName)
	{
		Mod newBeginnings = default(Mod);
		if (ModLoader.TryGetMod("NewBeginnings", ref newBeginnings))
		{
			return (bool)newBeginnings.Call(new object[3]
			{
				"PlayerHasOrigin",
				player,
				"ThoriumMod" + originName
			});
		}
		return false;
	}
}
