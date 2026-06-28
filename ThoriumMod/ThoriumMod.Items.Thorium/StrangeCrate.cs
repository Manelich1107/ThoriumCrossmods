using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.Thorium;

/// <summary>
/// Pre-HM Version of <see cref="T:ThoriumMod.Items.Thorium.WondrousCrate" />
/// </summary>
public class StrangeCrate : FishingCrateItemBase
{
	public override int PlaceStyle => 0;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 10;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		LeadingConditionRule rareLootRule = new LeadingConditionRule((IItemDropRuleCondition)(object)Extensions.ToDropCondition(Condition.DownedEowOrBoc, (ShowItemDropInUI)2, true));
		IItemDropRule coinRule = ItemDropRule.NotScalingWithLuck(73, 4, 5, 10);
		IItemDropRule ingotsRule = (IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumBar>(), 1, 3, 9),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaiteBar>(), 1, 3, 9)
		});
		IItemDropRule[] rareLoot = (IItemDropRule[])(object)new IItemDropRule[2] { coinRule, ingotsRule };
		Chains.OnSuccess((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		ingotsRule = ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumBar>(), 4, 3, 9);
		rareLoot = (IItemDropRule[])(object)new IItemDropRule[2] { coinRule, ingotsRule };
		Chains.OnFailedConditions((IItemDropRule)(object)rareLootRule, ItemDropRule.AlwaysAtleastOneSuccess(rareLoot), false);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)rareLootRule);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SmoothCoal>(), 1, 8, 20),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumOre>(), 1, 8, 20)
		}));
		LeadingConditionRule potionRule = new LeadingConditionRule((IItemDropRuleCondition)new IsCrimson());
		OneFromRulesRule crimsonPotions = new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[4]
		{
			ItemDropRule.NotScalingWithLuck(2347, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(2322, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(296, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(304, 1, 2, 4)
		});
		Chains.OnSuccess((IItemDropRule)(object)potionRule, (IItemDropRule)(object)crimsonPotions, false);
		OneFromRulesRule corruptionPotions = new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[4]
		{
			ItemDropRule.NotScalingWithLuck(2349, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(2322, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(296, 1, 2, 4),
			ItemDropRule.NotScalingWithLuck(304, 1, 2, 4)
		});
		Chains.OnFailedConditions((IItemDropRule)(object)potionRule, (IItemDropRule)(object)corruptionPotions, false);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)potionRule);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<HightechSonarDevice>(), 80, 1, 1));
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
