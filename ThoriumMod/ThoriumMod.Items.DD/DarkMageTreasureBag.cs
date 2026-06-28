using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.ItemDropRules;

namespace ThoriumMod.Items.DD;

[LegacyName(new string[] { "DarkMageBag" })]
public class DarkMageTreasureBag : TreasureBagBase
{
	public override int BossType => 564;

	public override bool DropDevSets => false;

	public override void SafeSetStaticDefaults()
	{
		Sets.PreHardmodeLikeBossBag[((ModItem)this).Item.type] = true;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)new MultipleFromRulesRule(2, 1, ItemDropRule.Common(ModContent.ItemType<DarkTome>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TabooWand>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<DarkMageStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ArcaneAnelace>(), 1, 30, 30)));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(3817, 1, 3, 5));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
