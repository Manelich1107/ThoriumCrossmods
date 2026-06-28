using RedemptionBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace RedemptionBardHealer;

public class TreasureBags : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("Redemption");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			if (item.type != mor.Find<ModItem>("ErhanBag").Type && item.type != mor.Find<ModItem>("ThornBag").Type && item.type != mor.Find<ModItem>("KeeperBag").Type && item.type != mor.Find<ModItem>("SoIBag").Type && item.type != mor.Find<ModItem>("SlayerBag").Type && item.type != mor.Find<ModItem>("OmegaOblitBag").Type)
			{
				return item.type == mor.Find<ModItem>("PZBag").Type;
			}
			return true;
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "ErhanBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<CrusadersWarHorn>(),
				ModContent.ItemType<HolyChalice>()
			}));
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "ThornBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<TheTwig>(),
				ModContent.ItemType<LeafLyre>(),
				ModContent.ItemType<CursedSporeKnife>()
			}));
			return;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "KeeperBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<HauntedGramophone>(),
				ModContent.ItemType<GroomsGift>()
			}));
			return;
		}
		ModItem modItem4 = item.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "SoIBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<BlackPlague>(),
				ModContent.ItemType<ReverseGeigerCounter>(),
				ModContent.ItemType<NoceboEffect>()
			}));
			return;
		}
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "SlayerBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<IonWind>(),
				ModContent.ItemType<RendingCoil>(),
				ModContent.ItemType<EMStabber>()
			}));
			return;
		}
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "OmegaOblitBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<Oboeterator>(),
				ModContent.ItemType<OmegaDefibrillator>(),
				ModContent.ItemType<ScorchingScalpel>()
			}));
			return;
		}
		ModItem modItem7 = item.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "PZBag")
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
			{
				ModContent.ItemType<HalfLife>(),
				ModContent.ItemType<RadiumGuitar>(),
				ModContent.ItemType<AtomSplitter>()
			}));
		}
	}
}
