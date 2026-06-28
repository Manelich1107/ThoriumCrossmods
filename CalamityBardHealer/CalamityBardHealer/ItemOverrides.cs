using CalamityBardHealer.Items;
using Terraria;
using Terraria.ModLoader;

namespace CalamityBardHealer;

public class ItemOverrides : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			if (item.type != calamity.Find<ModItem>("AnahitasArpeggio").Type && item.type != calamity.Find<ModItem>("BelchingSaxophone").Type)
			{
				return item.type == calamity.Find<ModItem>("FaceMelter").Type;
			}
			return true;
		}
		return false;
	}

	public override void PostUpdate(Item item)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			if (item.type == calamity.Find<ModItem>("AnahitasArpeggio").Type)
			{
				item.ChangeItemType(ModContent.ItemType<AnahitasArpeggio>());
			}
			else if (item.type == calamity.Find<ModItem>("BelchingSaxophone").Type)
			{
				item.ChangeItemType(ModContent.ItemType<BelchingSaxophone>());
			}
			else if (item.type == calamity.Find<ModItem>("FaceMelter").Type)
			{
				item.ChangeItemType(ModContent.ItemType<FaceMelter>());
			}
		}
	}

	public override void UpdateInventory(Item item, Player player)
	{
		((GlobalItem)this).PostUpdate(item);
	}
}
