using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;

namespace ThoriumMod.Items.Depths;

/// <summary>
/// Pre-HM Version of <see cref="T:ThoriumMod.Items.Depths.AbyssalCrate" />
/// </summary>
public class AquaticDepthsCrate : FishingCrateItemBase
{
	public override int PlaceStyle => 2;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		IItemDropRule coinRule = ItemDropRule.NotScalingWithLuck(73, 4, 4, 12);
		OneFromRulesRule chestRule = new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<BubbleConch>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AnglerBowl>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<RainStone>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SteelDrum>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SeaTurtlesBulwark>(), 1, 1, 1)
		});
		OneFromRulesRule ingotsRule = new OneFromRulesRule(3, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaiteBar>(), 1, 4, 7),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<DepthScale>(), 1, 4, 7)
		});
		IItemDropRule[] rareLoot = (IItemDropRule[])(object)new IItemDropRule[3]
		{
			coinRule,
			(IItemDropRule)chestRule,
			(IItemDropRule)ingotsRule
		};
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.AlwaysAtleastOneSuccess(rareLoot));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(3, (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.NotScalingWithLuck(2327, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<AquaPotion>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(302, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(304, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(291, 1, 1, 1)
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
