using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.DemonBlood;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Dragon;
using ThoriumMod.Items.Dread;
using ThoriumMod.Items.Flesh;
using ThoriumMod.Items.Geode;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.Titan;

namespace ThoriumMod.Items.Thorium;

/// <summary>
/// HM Version of <see cref="T:ThoriumMod.Items.Thorium.StrangeCrate" />
/// </summary>
public class WondrousCrate : FishingCrateItemBase
{
	public override int PlaceStyle => 3;

	public override void SafeSetStaticDefaults()
	{
		Sets.IsFishingCrateHardmode[((ModItem)this).Item.type] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Item.type] = ModContent.ItemType<StrangeCrate>();
		((ModItem)this).Item.ResearchUnlockCount = 10;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected O, but got Unknown
		LeadingConditionRule rareLootRule = new LeadingConditionRule((IItemDropRuleCondition)new DownedPlantera());
		IItemDropRule coinRule = ItemDropRule.NotScalingWithLuck(73, 4, 5, 10);
		IItemDropRule[] thoriumBarRules = (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumBar>(), 1, 3, 9),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaiteBar>(), 1, 3, 9)
		};
		IItemDropRule[] hmMaterialRules = (IItemDropRule[])(object)new IItemDropRule[4]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<GreenDragonScale>(), 1, 3, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<UnfathomableFlesh>(), 1, 3, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<HallowedCharm>(), 1, 3, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<CrystalGeode>(), 1, 3, 7)
		};
		IItemDropRule nonCoinLoot = ItemDropRule.SequentialRulesNotScalingWithLuck(4, (IItemDropRule[])(object)new IItemDropRule[3]
		{
			(IItemDropRule)new OneFromRulesRule(7, thoriumBarRules),
			(IItemDropRule)new OneFromRulesRule(3, hmMaterialRules),
			(IItemDropRule)new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[4]
			{
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<TitanicBar>(), 1, 2, 4),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<TitanicBar>(), 1, 2, 4),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DreadSoul>(), 1, 2, 4),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DemonBloodShard>(), 1, 2, 4)
			})
		});
		IItemDropRule[] rareLoot = (IItemDropRule[])(object)new IItemDropRule[2] { coinRule, nonCoinLoot };
		Chains.OnSuccess((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		Chains.OnSuccess((IItemDropRule)(object)rareLootRule, ItemDropRule.NotScalingWithLuck(ModContent.ItemType<HightechSonarDevice>(), 60, 1, 1), false);
		nonCoinLoot = ItemDropRule.SequentialRulesNotScalingWithLuck(4, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			(IItemDropRule)new OneFromRulesRule(3, thoriumBarRules),
			(IItemDropRule)new OneFromRulesRule(1, hmMaterialRules)
		});
		rareLoot = (IItemDropRule[])(object)new IItemDropRule[2] { coinRule, nonCoinLoot };
		Chains.OnFailedConditions((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		Chains.OnFailedConditions((IItemDropRule)(object)rareLootRule, ItemDropRule.NotScalingWithLuck(ModContent.ItemType<HightechSonarDevice>(), 70, 1, 1), false);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)rareLootRule);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SmoothCoal>(), 1, 8, 20),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumOre>(), 1, 8, 20)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.NotScalingWithLuck(2347, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(2349, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(2322, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(296, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(304, 1, 2, 4)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(520, 1, 2, 5),
			ItemDropRule.NotScalingWithLuck(521, 1, 2, 5)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(188, 1, 5, 17),
			ItemDropRule.NotScalingWithLuck(189, 1, 5, 17)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(2675, 1, 2, 6),
			ItemDropRule.NotScalingWithLuck(2676, 1, 2, 6)
		}));
		if (ThoriumConfigServer.Instance.donatorAccessories.toggleDrownedDoubloon)
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DrownedDoubloon>(), 15, 1, 1));
		}
	}
}
