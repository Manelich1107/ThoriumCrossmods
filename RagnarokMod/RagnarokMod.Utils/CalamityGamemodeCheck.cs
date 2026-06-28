using Terraria.ModLoader;

namespace RagnarokMod.Utils;

public class CalamityGamemodeCheck
{
	public static bool isDeath
	{
		get
		{
			Mod Calamity = default(Mod);
			if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				return (bool)Calamity.Call(new object[2] { "GetDifficultyActive", "death" });
			}
			return false;
		}
	}

	public static bool isRevengeance
	{
		get
		{
			Mod Calamity = default(Mod);
			if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				return (bool)Calamity.Call(new object[2] { "GetDifficultyActive", "revengeance" });
			}
			return false;
		}
	}

	public static bool isBossrush
	{
		get
		{
			Mod Calamity = default(Mod);
			if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				return (bool)Calamity.Call(new object[2] { "GetDifficultyActive", "bossrush" });
			}
			return false;
		}
	}
}
