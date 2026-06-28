using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.NPCs.BossTheGrandThunderBird;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

[LegacyName(new string[] { "ThunderBirdBag" })]
public class TheGrandThunderBirdTreasureBag : TreasureBagBase
{
	public override int BossType => ModContent.NPCType<TheGrandThunderBird>();

	public override void SafeSetStaticDefaults()
	{
		Sets.PreHardmodeLikeBossBag[((ModItem)this).Item.type] = true;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		SharedBossLootSystem.AggregateRulesFromBoss(BossType, (ILoot)(object)itemLoot, bag: true);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ZephyrsGrip>(), 1, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AncientStormMask>(), 25, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
