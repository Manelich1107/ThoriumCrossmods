using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;

namespace ThoriumMod.Items.BossMini;

[LegacyName(new string[] { "MartianSaucerBag" })]
public class MartianSaucerTreasureBag : TreasureBagBase
{
	public override int BossType => 395;

	public override bool DropDevSets => false;

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		SharedBossLootSystem.AggregateRulesFromBoss(BossType, (ILoot)(object)itemLoot, bag: true);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(2860, 1, 25, 50));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
