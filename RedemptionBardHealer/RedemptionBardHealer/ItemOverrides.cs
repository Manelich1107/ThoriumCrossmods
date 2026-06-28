using RedemptionBardHealer.Items;
using Terraria;
using Terraria.ModLoader;

namespace RedemptionBardHealer;

public class ItemOverrides : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			return item.type == mor.Find<ModItem>("Synthesizer").Type;
		}
		return false;
	}

	public override void PostUpdate(Item item)
	{
		item.ChangeItemType(ModContent.ItemType<Synthesizer>());
	}

	public override void UpdateInventory(Item item, Player player)
	{
		((GlobalItem)this).PostUpdate(item);
	}
}
