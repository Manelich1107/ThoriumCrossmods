using SOTS;
using Terraria;
using Terraria.ModLoader;

namespace SOTSBardHealer;

public class SerpentsTongueInGuardianAngelSoul : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("ssm");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ssm")
		{
			ModItem modItem2 = item.ModItem;
			if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "GuardianAngelsSoul")
			{
				return true;
			}
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Mod.Name : null) == "FargowiltasSouls")
		{
			ModItem modItem4 = item.ModItem;
			if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "UniverseSoul"))
			{
				ModItem modItem5 = item.ModItem;
				return ((modItem5 != null) ? ((ModType)modItem5).Name : null) == "EternitySoul";
			}
			return true;
		}
		return false;
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		SOTSPlayer.ModPlayer(player).HarvestersScythe = true;
	}
}
