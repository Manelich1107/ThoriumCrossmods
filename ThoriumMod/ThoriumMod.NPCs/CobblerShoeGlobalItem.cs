using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public class CobblerShoeGlobalItem : GlobalItem
{
	public static bool ValidItemToSpawn(Item item)
	{
		if (item.shoeSlot <= 0 && item.type != 285)
		{
			return item.type == 212;
		}
		return true;
	}

	public override bool AppliesToEntity(Item entity, bool lateInstantiation)
	{
		if (lateInstantiation)
		{
			return ValidItemToSpawn(entity);
		}
		return false;
	}

	public override void UpdateInventory(Item item, Player player)
	{
		player.GetModPlayer<CobblerShoePlayer>().hasShoeInInventory = true;
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		player.GetModPlayer<CobblerShoePlayer>().hasShoeEquipped = true;
	}
}
