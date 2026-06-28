using SpookyBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace SpookyBardHealer;

public class TreasureBags : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("Spooky");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			if (item.type != spooky.Find<ModItem>("BossBagOrroboro").Type && item.type != spooky.Find<ModItem>("BossBagMoco").Type && item.type != spooky.Find<ModItem>("BossBagSpookySpirit").Type && item.type != spooky.Find<ModItem>("BossBagRotGourd").Type && item.type != spooky.Find<ModItem>("BossBagBigBone").Type)
			{
				return item.type == spooky.Find<ModItem>("BossBagDaffodil").Type;
			}
			return true;
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "BossBagOrroboro")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[4]
			{
				ModContent.ItemType<Backbone>(),
				ModContent.ItemType<Orriata>(),
				ModContent.ItemType<Sclerinet>(),
				ModContent.ItemType<SubclavianTrumpet>()
			}));
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "BossBagMoco")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<Olfactor>(),
				ModContent.ItemType<Sneezoo>()
			}));
			return;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "BossBagSpookySpirit")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<ForbiddenCrucifix>(),
				ModContent.ItemType<ManlessHorseHead>()
			}));
			return;
		}
		ModItem modItem4 = item.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "BossBagRotGourd")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<RotGuard>(),
				ModContent.ItemType<Gourdnade>(),
				ModContent.ItemType<Pumpkaracas>()
			}));
			return;
		}
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "BossBagBigBone")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<ScreamWhistle>(),
				ModContent.ItemType<BloomRazor>(),
				ModContent.ItemType<TendrilRoseSanguine>()
			}));
			return;
		}
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "BossBagDaffodil")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<SongFlower>(),
				ModContent.ItemType<PotofPain>(),
				ModContent.ItemType<Dandelizer>()
			}));
		}
	}
}
