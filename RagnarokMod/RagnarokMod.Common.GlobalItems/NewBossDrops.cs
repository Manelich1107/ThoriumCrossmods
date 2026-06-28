using System;
using CalamityMod;
using CalamityMod.Items.TreasureBags;
using RagnarokMod.Items.BardItems.Accessories;
using RagnarokMod.Items.BardItems.Percussion;
using RagnarokMod.Items.BardItems.String;
using RagnarokMod.Items.BardItems.Wind;
using RagnarokMod.Items.HealerItems.Accessories;
using RagnarokMod.Items.HealerItems.Other;
using RagnarokMod.Items.HealerItems.Scythes;
using RagnarokMod.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.BossBoreanStrider;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Items.BossQueenJellyfish;
using ThoriumMod.Items.BossStarScouter;
using ThoriumMod.Items.BossTheGrandThunderBird;
using ThoriumMod.Items.BossViscount;

namespace RagnarokMod.Common.GlobalItems;

public class NewBossDrops : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation)
	{
		return item.type == ModContent.ItemType<TheGrandThunderBirdTreasureBag>() || item.type == ModContent.ItemType<QueenJellyfishTreasureBag>() || item.type == ModContent.ItemType<StarScouterTreasureBag>() || item.type == ModContent.ItemType<GraniteEnergyStormTreasureBag>() || item.type == ModContent.ItemType<BuriedChampionTreasureBag>() || item.type == ModContent.ItemType<BoreanStriderTreasureBag>() || item.type == ModContent.ItemType<PerforatorBag>() || item.type == ModContent.ItemType<CalamitasCloneBag>() || item.type == ModContent.ItemType<ProvidenceBag>() || item.type == ModContent.ItemType<FallenBeholderTreasureBag>() || item.type == ModContent.ItemType<ForgottenOneTreasureBag>() || item.type == ModContent.ItemType<PolterghastBag>() || item.type == ModContent.ItemType<CalamitasCoffer>() || item.type == ModContent.ItemType<OldDukeBag>() || item.type == ModContent.ItemType<YharonBag>() || item.type == ModContent.ItemType<BrimstoneElementalBag>() || item.type == ModContent.ItemType<LeviathanBag>() || item.type == ModContent.ItemType<DesertScourgeBag>() || item.type == ModContent.ItemType<HiveMindBag>() || item.type == ModContent.ItemType<CrabulonBag>() || item.type == ModContent.ItemType<AstrumAureusBag>() || item.type == ModContent.ItemType<SlimeGodBag>() || item.type == ModContent.ItemType<RavagerBag>() || item.type == ModContent.ItemType<ViscountTreasureBag>() || item.type == ModContent.ItemType<DraedonBag>();
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		if (item.type == ModContent.ItemType<QueenJellyfishTreasureBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<QueenJelly>(), 1, 4, 16));
		}
		if (item.type == ModContent.ItemType<ViscountTreasureBag>())
		{
			((ILoot)(object)itemLoot).AddBatDroppings();
		}
		if (item.type == ModContent.ItemType<StarScouterTreasureBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StrangeAlienMotherBoard>(), 1, 4, 6));
		}
		if (item.type == ModContent.ItemType<GraniteEnergyStormTreasureBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EmpoweredGranite>(), 1, 1, 10));
		}
		if (item.type == ModContent.ItemType<BuriedChampionTreasureBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EnchantedMarble>(), 1, 1, 10));
		}
		if (item.type == ModContent.ItemType<BoreanStriderTreasureBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StriderFang>(), 1, 5, 10));
		}
		if (item.type == ModContent.ItemType<FallenBeholderTreasureBag>())
		{
			DropHelper.Add((ILoot)(object)itemLoot, ModContent.ItemType<VoidseerPearl>(), 1, 1, 1);
		}
		if (item.type == ModContent.ItemType<ForgottenOneTreasureBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EldritchShellFragment>(), 1, 1, 3));
		}
		if (item.type == ModContent.ItemType<PerforatorBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[2]
			{
				ModContent.ItemType<EquivalentExchange>(),
				ModContent.ItemType<Shredder>()
			}));
		}
		if (item.type == ModContent.ItemType<CalamitasCloneBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<CalamityBell>() }));
		}
		if (item.type == ModContent.ItemType<ProvidenceBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<ProfanedBell>() }));
		}
		if (item.type == ModContent.ItemType<PolterghastBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[2]
			{
				ModContent.ItemType<PhantasmalEdge>(),
				ModContent.ItemType<Ectambourine>()
			}));
		}
		if (item.type == ModContent.ItemType<CalamitasCoffer>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<Lamentation>() }));
		}
		if (item.type == ModContent.ItemType<OldDukeBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[2]
			{
				ModContent.ItemType<Virusprayer>(),
				ModContent.ItemType<ToxicWaves>()
			}));
		}
		if (item.type == ModContent.ItemType<YharonBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<DragonForce>() }));
		}
		if (item.type == ModContent.ItemType<BrimstoneElementalBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<BrimScythe>() }));
		}
		if (item.type == ModContent.ItemType<LeviathanBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[2]
			{
				ModContent.ItemType<LeviathanHeart>(),
				ModContent.ItemType<SirenScale>()
			}));
		}
		if (item.type == ModContent.ItemType<DesertScourgeBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<ScourgesFrets>() }));
		}
		if (item.type == ModContent.ItemType<HiveMindBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<InfectedOcarina>() }));
		}
		if (item.type == ModContent.ItemType<CrabulonBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<FungalCastanets>() }));
		}
		if (item.type == ModContent.ItemType<AstrumAureusBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<StellarRiff>() }));
		}
		if (item.type == ModContent.ItemType<SlimeGodBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[2]
			{
				ModContent.ItemType<CorroslimeBass>(),
				ModContent.ItemType<CrimslimeOboe>()
			}));
		}
		if (item.type == ModContent.ItemType<RavagerBag>())
		{
			((ItemLoot)(ref itemLoot)).Add(DropHelper.CalamityStyle(DropHelper.BagWeaponDropRateFraction, new int[1] { ModContent.ItemType<Splattercannon>() }));
		}
		if (item.type == ModContent.ItemType<DraedonBag>())
		{
			LeadingConditionRule thanatos = DropHelper.DefineConditionalDropSet((ILoot)(object)itemLoot, (Func<bool>)(() => DownedBossSystem.downedThanatos));
			DropHelper.Add(thanatos, ModContent.ItemType<ExecutionerMark05>(), 1, 1, 1, false);
		}
	}
}
