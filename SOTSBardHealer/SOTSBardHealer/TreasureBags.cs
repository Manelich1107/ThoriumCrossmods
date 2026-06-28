using SOTSBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace SOTSBardHealer;

public class TreasureBags : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("SOTS");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			return item.type == sots.Find<ModItem>("PinkyBag").Type;
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "PinkyBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<GoopwoodReap>(),
				ModContent.ItemType<GoopwoodSplit>(),
				ModContent.ItemType<GoopwoodWiggle>()
			}));
		}
	}
}
