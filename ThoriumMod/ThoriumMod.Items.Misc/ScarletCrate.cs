using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Items.TransformItems;

namespace ThoriumMod.Items.Misc;

/// <summary>
/// Pre-HM Version of <see cref="T:ThoriumMod.Items.Misc.SinisterCrate" />
/// </summary>
public class ScarletCrate : FishingCrateItemBase
{
	public override int PlaceStyle => 1;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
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
		IItemDropRule ingotsRule = ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumBar>(), 4, 2, 7);
		IItemDropRule[] rareLoot = (IItemDropRule[])(object)new IItemDropRule[4]
		{
			coinRule,
			(IItemDropRule)chestRule,
			(IItemDropRule)gemRingsRule,
			ingotsRule
		};
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.AlwaysAtleastOneSuccess(rareLoot));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[3]
		{
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LifeQuartz>(), 1, 2, 8),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SmoothCoal>(), 1, 8, 20),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ThoriumOre>(), 1, 8, 20)
		}));
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[6]
		{
			ItemDropRule.NotScalingWithLuck(2348, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<BloodPotion>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(288, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(2323, 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ConflagrationPotion>(), 1, 1, 1),
			ItemDropRule.NotScalingWithLuck(305, 1, 1, 1)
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
