using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.ZRemoved;
using ThoriumMod.NPCs.BossThePrimordials;

namespace ThoriumMod.Items.BossThePrimordials;

[LegacyName(new string[] { "RagBag" })]
public class ThePrimordialsTreasureBag : TreasureBagBase
{
	public override int BossType => ModContent.NPCType<DreamEater>();

	public override LocalizedText DisplayName => TreasureBagBase.TreasureBagText.WithFormatArgs(new object[1] { DreamEater.ThePrimordialsText });

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		GrabBagNoLuckSystem.ApplyNoLuck.Add(((ModItem)this).Item.type);
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<InfernoEssence>(), 1, 20, 20));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<OceanEssence>(), 1, 20, 20));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DeathEssence>(), 1, 20, 20));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DormantHammer>(), 1, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TheOmegaCore>(), 1, 1, 1));
		if (ThoriumConfigServer.Instance.donatorWeapons.toggleBowofLight)
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BowofLight>(), 100, 1, 1));
		}
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ThoriumPartyHat>(), 1, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AquaMask>(), 7, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<OmniMask>(), 7, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SlagMask>(), 7, 1, 1));
	}
}
