using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework;

public class PercussionInstruments : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ThoriumMod")
		{
			ModItem modItem2 = item.ModItem;
			if (modItem2 == null || !((ModType)modItem2).Name.EndsWith("Drum"))
			{
				ModItem modItem3 = item.ModItem;
				return ((modItem3 != null) ? ((ModType)modItem3).Name : null) == "Bongos";
			}
			return true;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		item.holdStyle = 5;
		item.useStyle = 12;
	}
}
