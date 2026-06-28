using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Lodestone;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Items.TransformItems;
using ThoriumMod.Items.Valadium;

namespace ThoriumMod.Items.Misc;

/// <summary>
/// HM Version of <see cref="T:ThoriumMod.Items.Misc.ScarletCrate" />
/// </summary>
public class SinisterCrate : FishingCrateItemBase
{
	public override int PlaceStyle => 4;

	public override void SafeSetStaticDefaults()
	{
		Sets.IsFishingCrateHardmode[((ModItem)this).Item.type] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Item.type] = ModContent.ItemType<ScarletCrate>();
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected O, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Expected O, but got Unknown
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected O, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		DownedFallenBeholderCondition downedFallenBeholderCondition = new DownedFallenBeholderCondition();
		LeadingConditionRule rareLootRule = new LeadingConditionRule((IItemDropRuleCondition)(object)downedFallenBeholderCondition);
		IItemDropRule coinRule = ItemDropRule.NotScalingWithLuck(73, 4, 5, 12);
		OneFromRulesRule chestRule = new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[8]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<MixTape>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LootRang>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<MagmaCharm>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SpringSteps>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DeepStaff>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<MagmaLocket>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SpringHook>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(906, 1, 1, 1)
		});
		OneFromRulesRule gemRingsRule = new OneFromRulesRule(4, ThoriumCacheHandler.GemRings.Select((int item) => ItemDropRule.NotScalingWithLuck(item, 1, 1, 1)).ToArray());
		IItemDropRule ingotsRule = ItemDropRule.SequentialRulesNotScalingWithLuck(4, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumBar>(), 3, 2, 7),
			(IItemDropRule)new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[2]
			{
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ValadiumIngot>(), 1, 1, 3),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LodeStoneIngot>(), 1, 1, 3)
			})
		});
		IItemDropRule[] rareLoot = (IItemDropRule[])(object)new IItemDropRule[4]
		{
			coinRule,
			(IItemDropRule)chestRule,
			(IItemDropRule)gemRingsRule,
			ingotsRule
		};
		Chains.OnSuccess((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		ingotsRule = ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumBar>(), 4, 2, 7);
		rareLoot = (IItemDropRule[])(object)new IItemDropRule[4]
		{
			coinRule,
			(IItemDropRule)chestRule,
			(IItemDropRule)gemRingsRule,
			ingotsRule
		};
		Chains.OnFailedConditions((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)rareLootRule);
		LeadingConditionRule oresRule = new LeadingConditionRule((IItemDropRuleCondition)(object)downedFallenBeholderCondition);
		OneFromRulesRule oresRuleSet = new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[7]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LifeQuartz>(), 1, 2, 8),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SmoothCoal>(), 1, 8, 20),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumOre>(), 1, 8, 20),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ValadiumChunk>(), 1, 3, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ValadiumChunk>(), 1, 3, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LodeStoneChunk>(), 1, 3, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LodeStoneChunk>(), 1, 3, 7)
		});
		Chains.OnSuccess((IItemDropRule)(object)oresRule, (IItemDropRule)(object)oresRuleSet, false);
		oresRuleSet = new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[3]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LifeQuartz>(), 1, 2, 8),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SmoothCoal>(), 1, 8, 20),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumOre>(), 1, 8, 20)
		});
		Chains.OnFailedConditions((IItemDropRule)(object)oresRule, (IItemDropRule)(object)oresRuleSet, false);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)oresRule);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[6]
		{
			ItemDropRule.NotScalingWithLuck(2348, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<BloodPotion>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(288, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(2323, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ConflagrationPotion>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(305, 1, 1, 1)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(520, 1, 1, 3),
			ItemDropRule.NotScalingWithLuck(521, 1, 1, 3)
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
	}
}
