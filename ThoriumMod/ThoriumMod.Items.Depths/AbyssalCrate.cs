using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.BardItems;

namespace ThoriumMod.Items.Depths;

/// <summary>
/// HM Version of <see cref="T:ThoriumMod.Items.Depths.AquaticDepthsCrate" />
/// </summary>
public class AbyssalCrate : FishingCrateItemBase
{
	public override int PlaceStyle => 5;

	public override void SafeSetStaticDefaults()
	{
		Sets.IsFishingCrateHardmode[((ModItem)this).Item.type] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Item.type] = ModContent.ItemType<AquaticDepthsCrate>();
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		LeadingConditionRule rareLootRule = new LeadingConditionRule((IItemDropRuleCondition)(object)new DownedFallenBeholderCondition());
		IItemDropRule coinRule = ItemDropRule.NotScalingWithLuck(73, 4, 4, 12);
		OneFromRulesRule chestRule = new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<BubbleConch>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AnglerBowl>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<RainStone>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SteelDrum>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SeaTurtlesBulwark>(), 1, 1, 1)
		});
		IItemDropRule ingotsRule = ItemDropRule.SequentialRulesNotScalingWithLuck(3, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			(IItemDropRule)new OneFromRulesRule(3, (IItemDropRule[])(object)new IItemDropRule[2]
			{
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaiteBar>(), 1, 4, 7),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DepthScale>(), 1, 4, 7)
			}),
			(IItemDropRule)new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[2]
			{
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaiteBar>(), 1, 4, 7),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AbyssalChitin>(), 1, 4, 7)
			})
		});
		IItemDropRule[] rareLoot = (IItemDropRule[])(object)new IItemDropRule[3]
		{
			coinRule,
			(IItemDropRule)chestRule,
			ingotsRule
		};
		Chains.OnSuccess((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		ingotsRule = (IItemDropRule)new OneFromRulesRule(3, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaiteBar>(), 1, 4, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DepthScale>(), 1, 4, 7)
		});
		rareLoot = (IItemDropRule[])(object)new IItemDropRule[3]
		{
			coinRule,
			(IItemDropRule)chestRule,
			ingotsRule
		};
		Chains.OnFailedConditions((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)rareLootRule);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(3, (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.NotScalingWithLuck(2327, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaPotion>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(302, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(304, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(291, 1, 1, 1)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(520, 1, 1, 3),
			ItemDropRule.NotScalingWithLuck(521, 1, 1, 3)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SpringWater>(), 1, 6, 16),
			ItemDropRule.NotScalingWithLuck(189, 1, 6, 16)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(2675, 1, 2, 6),
			ItemDropRule.NotScalingWithLuck(2676, 1, 2, 6)
		}));
	}
}
