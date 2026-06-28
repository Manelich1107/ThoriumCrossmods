using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Items.DD;

[LegacyName(new string[] { "OgreBag" })]
public class OgreTreasureBag : TreasureBagBase
{
	public override int BossType => 576;

	public override bool DropDevSets => false;

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new CookIsNotSellingEtherianGrogCondition(), ModContent.ItemType<BrewBlueprint>(), 1, 1, 1, 1));
		IItemDropRule ogreSnotGunRule = ItemDropRule.Common(ModContent.ItemType<OgreSnotGun>(), 1, 1, 1);
		Chains.OnSuccess(ogreSnotGunRule, ItemDropRule.Common(ModContent.ItemType<SnotBall>(), 1, 75, 150), true);
		((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<OgreSandal>(), 1, 1, 1), ogreSnotGunRule));
		if (ThoriumConfigServer.Instance.donatorWeapons.toggleHippocraticrossbow)
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Hippocraticrossbow>(), 2, 1, 1));
		}
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
