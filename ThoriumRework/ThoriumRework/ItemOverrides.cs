using Terraria;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework;

public class ItemOverrides : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().vanillaBard;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		if (item.type != 494)
		{
			return item.type == 4715;
		}
		return true;
	}

	public override void UpdateInventory(Item item, Player player)
	{
		item.ChangeItemType((item.type == 494) ? ModContent.ItemType<MagicalHarp>() : ModContent.ItemType<StellarTune>());
	}

	public override void PostUpdate(Item item)
	{
		item.ChangeItemType((item.type == 494) ? ModContent.ItemType<MagicalHarp>() : ModContent.ItemType<StellarTune>());
	}
}
