using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.NPCs.BossViscount;

namespace ThoriumMod.Items.BossViscount;

[LegacyName(new string[] { "CountBag" })]
public class ViscountTreasureBag : TreasureBagBase
{
	public override int BossType => ModContent.NPCType<Viscount>();

	public override void SafeSetStaticDefaults()
	{
		Sets.PreHardmodeLikeBossBag[((ModItem)this).Item.type] = true;
	}

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		SharedBossLootSystem.AggregateRulesFromBoss(BossType, (ILoot)(object)itemLoot, bag: true);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<VampireCatalyst>(), 1, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
	}
}
