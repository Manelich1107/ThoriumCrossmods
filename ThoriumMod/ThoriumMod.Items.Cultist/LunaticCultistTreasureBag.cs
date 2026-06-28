using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Items.Cultist;

[LegacyName(new string[] { "CultistBag" })]
public class LunaticCultistTreasureBag : TreasureBagBase
{
	public override int BossType => 439;

	public override bool DropDevSets => false;

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		SharedBossLootSystem.AggregateRulesFromBoss(BossType, (ILoot)(object)itemLoot, bag: true);
		if (ThoriumConfigServer.Instance.donatorVanities.toggleLunaticClothes)
		{
			IItemDropRule lunaticClothesRule = ItemDropRule.Common(ModContent.ItemType<LunaticsHood>(), 5, 1, 1);
			Chains.OnSuccess(lunaticClothesRule, ItemDropRule.Common(ModContent.ItemType<LunaticsRobe>(), 1, 1, 1), false);
			Chains.OnSuccess(lunaticClothesRule, ItemDropRule.Common(ModContent.ItemType<LunaticsLeggings>(), 1, 1, 1), false);
			((ItemLoot)(ref itemLoot)).Add(lunaticClothesRule);
		}
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AncientLight>(), 1, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
