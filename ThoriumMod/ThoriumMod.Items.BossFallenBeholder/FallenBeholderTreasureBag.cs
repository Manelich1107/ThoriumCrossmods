using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.NPCs.BossFallenBeholder;

namespace ThoriumMod.Items.BossFallenBeholder;

[LegacyName(new string[] { "BeholderBag" })]
public class FallenBeholderTreasureBag : TreasureBagBase
{
	public override int BossType => ModContent.NPCType<FallenBeholder>();

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		SharedBossLootSystem.AggregateRulesFromBoss(BossType, (ILoot)(object)itemLoot, bag: true);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<MirroroftheBeholder>(), 1, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
