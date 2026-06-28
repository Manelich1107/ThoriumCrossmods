using SpiritBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace SpiritBardHealer;

public class TreasureBags : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("SpiritMod");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			if (item.type != spirit.Find<ModItem>("BagOScarabs").Type && item.type != spirit.Find<ModItem>("DuskingBag").Type && item.type != spirit.Find<ModItem>("MJWBag").Type && item.type != spirit.Find<ModItem>("FlyerBag").Type)
			{
				return item.type == spirit.Find<ModItem>("ReachBossBag").Type;
			}
			return true;
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "BagOScarabs")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<GildedChakram>(),
				ModContent.ItemType<ScarabSong>()
			}));
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "DuskingBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<AntumbralTip>(),
				ModContent.ItemType<DawnPhantom>(),
				ModContent.ItemType<DuskSerenade>()
			}));
			return;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "MJWBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<BolatilusShells>(),
				ModContent.ItemType<MoonGelStaff>(),
				ModContent.ItemType<MoonJellyJazz>()
			}));
			return;
		}
		ModItem modItem4 = item.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "FlyerBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<Apostaracas>(),
				ModContent.ItemType<AvianBeak>(),
				ModContent.ItemType<Tashortinus>()
			}));
			return;
		}
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "ReachBossBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<Sporophyll>(),
				ModContent.ItemType<ThornBlow>(),
				ModContent.ItemType<LavenderAcupuncture>()
			}));
		}
	}
}
