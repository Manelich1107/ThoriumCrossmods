using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.Bronze;
using ThoriumMod.Items.Cultist;
using ThoriumMod.Items.DD;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Granite;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Icy;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.TransformItems;

namespace ThoriumMod.NPCs;

/// <summary>
/// Contains loot tables for bosses, and all other statically defined loot for bestiary compatibility
/// </summary>
public class LootGlobalNPC : GlobalNPC
{
	public override void SetStaticDefaults()
	{
		SetBossLoot();
	}

	private void SetBossLoot()
	{
		SharedBossLootSystem.ByType[439] = new SharedBossLootProvider(delegate(bool bag)
		{
			List<IItemDropRule> list = new List<IItemDropRule> { (IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<AncientFlame>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<AncientSpark>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<AncientFrost>(), 1, 1, 1)) };
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleEclipseFang)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<EclipseFang>(), 3, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleCosmicFluxStaff)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<CosmicFluxStaff>(), 3, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[491] = new SharedBossLootProvider(delegate
		{
			IItemDropRule val = ItemDropRule.Common(ModContent.ItemType<HandCannon>(), 1, 1, 1);
			Chains.OnSuccess(val, ItemDropRule.Common(ModContent.ItemType<SeethingCharge>(), 1, 75, 100), true);
			List<IItemDropRule> list = new List<IItemDropRule> { (IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<TheJuggernaut>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ShipsHelm>(), 1, 1, 1), val, ItemDropRule.Common(ModContent.ItemType<DutchmansAvarice>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TwentyFourCaratTuba>(), 1, 1, 1)) };
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleGreedfulGurdy)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<GreedfulGurdy>(), 10, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorOther.toggleGreedyMagnet)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<GreedyMagnet>(), 10, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[395] = new SharedBossLootProvider(delegate
		{
			List<IItemDropRule> list = new List<IItemDropRule> { (IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<LivewireCrasher>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<MolecularStabilizer>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TheTriangle>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<Turntable>(), 1, 1, 1)) };
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleSuperPlasmaCannon)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<SuperPlasmaCannon>(), 4, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleCosmicDagger)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<CosmicDagger>(), 4, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleKinetoscythe)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<Kinetoscythe>(), 4, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[50] = new SharedBossLootProvider(delegate(bool bag)
		{
			List<IItemDropRule> list = new List<IItemDropRule>
			{
				ItemDropRule.Common(ModContent.ItemType<ShinobiSlicer>(), 1, bag ? 100 : 75, bag ? 175 : 100),
				ItemDropRule.Common(ModContent.ItemType<TechniqueHiddenBlade>(), 2, 1, 1)
			};
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleGelGlove)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<GelGlove>(), 3, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[13] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule> { ItemDropRule.Common(ModContent.ItemType<EaterOfPain>(), 3, 1, 1) });
		SharedBossLootSystem.ByType[14] = SharedBossLootSystem.ByType[13];
		SharedBossLootSystem.ByType[15] = SharedBossLootSystem.ByType[13];
		SharedBossLootSystem.ByType[266] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule> { ItemDropRule.Common(ModContent.ItemType<TheStalker>(), 3, 1, 1) });
		SharedBossLootSystem.ByType[35] = new SharedBossLootProvider(delegate
		{
			List<IItemDropRule> list = new List<IItemDropRule>();
			if (ThoriumConfigServer.Instance.donatorOther.toggleGuildsStaff)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<GuildsStaff>(), 4, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[222] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(1124, 1, bag ? 20 : 10, bag ? 30 : 20),
			ItemDropRule.Common(ModContent.ItemType<HoneyHeart>(), 3, 1, 1)
		});
		SharedBossLootSystem.ByType[113] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule> { (IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<NinjaEmblem>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ClericEmblem>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BardEmblem>(), 1, 1, 1)) });
		SharedBossLootSystem.ByType[127] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<StrangePlating>(), 1, 12, bag ? 20 : 16),
			ItemDropRule.Common(ModContent.ItemType<LifePoweredEnergyCell>(), 1, (!bag) ? 1 : 2, bag ? 4 : 3)
		});
		SharedBossLootSystem.ByType[125] = SharedBossLootSystem.ByType[127];
		SharedBossLootSystem.ByType[126] = SharedBossLootSystem.ByType[125];
		SharedBossLootSystem.ByType[134] = SharedBossLootSystem.ByType[127];
		SharedBossLootSystem.ByType[262] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<BloomWeave>(), 1, 30, 30),
			ItemDropRule.Common(ModContent.ItemType<BudBomb>(), 1, bag ? 150 : 100, bag ? 200 : 150),
			(IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<VuvuzelaRed>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<VuvuzelaYellow>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<VuvuzelaGreen>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<VuvuzelaBlue>(), 1, 1, 1)),
			ItemDropRule.Common(ModContent.ItemType<VerdantOrnament>(), bag ? 3 : 4, 1, 1)
		});
		SharedBossLootSystem.ByType[668] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>());
		SharedBossLootSystem.ByType[370] = new SharedBossLootProvider(delegate
		{
			List<IItemDropRule> list = new List<IItemDropRule> { ItemDropRule.Common(ModContent.ItemType<DukesRegalCarnyx>(), 5, 1, 1) };
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleBrinefang)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<Brinefang>(), 4, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorOther.toggleSoulAnchor)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<SoulAnchor>(), 5, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[551] = new SharedBossLootProvider(delegate
		{
			List<IItemDropRule> list = new List<IItemDropRule>
			{
				ItemDropRule.Common(ModContent.ItemType<DragonFang>(), 3, 1, 1),
				ItemDropRule.Common(ModContent.ItemType<DragonHeartWand>(), 3, 1, 1),
				ItemDropRule.Common(ModContent.ItemType<BetsysBellow>(), 3, 1, 1)
			};
			if (ThoriumConfigServer.Instance.donatorOther.toggleValhallasDescent)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<ValhallasDescent>(), 1, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorOther.toggleMediumRareSteak)
			{
				list.Add(ItemDropRule.Common(ModContent.ItemType<MediumRareSteak>(), 1, 1, 1));
			}
			return list;
		});
		SharedBossLootSystem.ByType[398] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule> { (IItemDropRule)(object)new MultipleFromRulesRule(1, 3, 2, ItemDropRule.Common(ModContent.ItemType<AngelsEnd>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<LifeAndDeath>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<SonicAmplifier>(), 1, 1, 1)) });
	}

	public override void ModifyGlobalLoot(GlobalLoot globalLoot)
	{
		((GlobalLoot)(ref globalLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new AquaticDepthsKeyCondition(), ModContent.ItemType<AquaticDepthsBiomeKey>(), 2500, 1, 1, 1));
		((GlobalLoot)(ref globalLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new UnderworldKeyCondition(), ModContent.ItemType<UnderworldBiomeKey>(), 2500, 1, 1, 1));
		if (ThoriumConfigServer.Instance.donatorOther.toggleAbyssalWhistle)
		{
			((GlobalLoot)(ref globalLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new AbyssalWhistleCondition(), ModContent.ItemType<AbyssalWhistle>(), 100, 1, 1, 1));
		}
		((GlobalLoot)(ref globalLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new UnholyShardsCondition(), ModContent.ItemType<UnholyShards>(), 5, 2, 4, 1));
		((GlobalLoot)(ref globalLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new PharaohsBreathCondition(), ModContent.ItemType<PharaohsBreath>(), 10, 1, 1, 1));
		((GlobalLoot)(ref globalLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new SoulofPlightCondition(), ModContent.ItemType<SoulofPlight>(), 5, 1, 1, 1));
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1163: Expected O, but got Unknown
		//IL_117d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1184: Expected O, but got Unknown
		//IL_1185: Unknown result type (might be due to invalid IL or missing references)
		//IL_118c: Expected O, but got Unknown
		//IL_11a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11db: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11df: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1201: Unknown result type (might be due to invalid IL or missing references)
		//IL_1203: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Expected O, but got Unknown
		//IL_1213: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Unknown result type (might be due to invalid IL or missing references)
		//IL_1220: Expected O, but got Unknown
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_1227: Unknown result type (might be due to invalid IL or missing references)
		//IL_1232: Expected O, but got Unknown
		//IL_1237: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Unknown result type (might be due to invalid IL or missing references)
		//IL_1244: Expected O, but got Unknown
		//IL_1249: Unknown result type (might be due to invalid IL or missing references)
		//IL_124b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1256: Expected O, but got Unknown
		//IL_125b: Unknown result type (might be due to invalid IL or missing references)
		//IL_125d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1268: Expected O, but got Unknown
		//IL_12e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ed: Expected O, but got Unknown
		//IL_0aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab4: Expected O, but got Unknown
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Expected O, but got Unknown
		//IL_0c96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caa: Expected O, but got Unknown
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Expected O, but got Unknown
		//IL_1328: Unknown result type (might be due to invalid IL or missing references)
		//IL_132f: Expected O, but got Unknown
		//IL_0c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c70: Expected O, but got Unknown
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8d: Expected O, but got Unknown
		//IL_129f: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a9: Expected O, but got Unknown
		//IL_12a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ab: Expected O, but got Unknown
		//IL_114a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1154: Expected O, but got Unknown
		//IL_114f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1159: Expected O, but got Unknown
		//IL_0cdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce6: Expected O, but got Unknown
		//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Expected O, but got Unknown
		//IL_0d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Expected O, but got Unknown
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb0: Expected O, but got Unknown
		//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13eb: Expected O, but got Unknown
		//IL_10c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c8: Expected O, but got Unknown
		//IL_13c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ca: Expected O, but got Unknown
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Expected O, but got Unknown
		//IL_13a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a9: Expected O, but got Unknown
		//IL_12c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cc: Expected O, but got Unknown
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Expected O, but got Unknown
		//IL_1349: Unknown result type (might be due to invalid IL or missing references)
		//IL_1350: Expected O, but got Unknown
		//IL_1350: Unknown result type (might be due to invalid IL or missing references)
		//IL_135a: Expected O, but got Unknown
		//IL_1355: Unknown result type (might be due to invalid IL or missing references)
		//IL_135c: Expected O, but got Unknown
		//IL_1381: Unknown result type (might be due to invalid IL or missing references)
		//IL_1388: Expected O, but got Unknown
		//IL_0e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Expected O, but got Unknown
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		//IL_130e: Expected O, but got Unknown
		//IL_127f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Expected O, but got Unknown
		//IL_1116: Unknown result type (might be due to invalid IL or missing references)
		//IL_1120: Expected O, but got Unknown
		//IL_111b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1125: Expected O, but got Unknown
		//IL_1417: Unknown result type (might be due to invalid IL or missing references)
		//IL_141e: Expected O, but got Unknown
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Expected O, but got Unknown
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Expected O, but got Unknown
		NotExpert notExpert = new NotExpert();
		IsExpert isExpert = new IsExpert();
		bool dropsCorrodlingStaff = ThoriumConfigServer.Instance.donatorWeapons.toggleCorrodlingStaff;
		bool dropsFireAxe = ThoriumConfigServer.Instance.donatorWeapons.toggleFireAxe;
		bool dropsLuckyRabbitsFoot = ThoriumConfigServer.Instance.donatorAccessories.toggleLuckyRabbitsFoot;
		bool dropsModelGun = ThoriumConfigServer.Instance.donatorOther.toggleModelGun;
		switch (npc.type)
		{
		case 18:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<NursePurse>(), 1, 1, 1));
			break;
		case 447:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AncientCheeseBlock>(), 1, 1, 1));
			break;
		case 299:
		case 538:
		case 639:
		case 640:
		case 641:
		case 642:
		case 643:
		case 644:
		case 645:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SinisterAcorn>(), 100, 1, 1));
			break;
		case 539:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SinisterAcorn>(), 1, 1, 1));
			break;
		case 46:
		case 303:
		case 337:
		case 540:
		case 646:
		case 647:
		case 648:
		case 649:
		case 650:
		case 651:
		case 652:
			if (dropsLuckyRabbitsFoot)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LuckyRabbitsFoot>(), 50, 1, 1));
			}
			break;
		case 47:
		case 464:
			if (dropsLuckyRabbitsFoot)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LuckyRabbitsFoot>(), 10, 1, 1));
			}
			break;
		case 443:
			if (dropsLuckyRabbitsFoot)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LuckyRabbitsFoot>(), 1, 1, 1));
			}
			break;
		case 93:
			if (ThoriumConfigServer.Instance.donatorOther.toggleGarlicBread)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GarlicBread>(), 100, 1, 1));
			}
			break;
		case 85:
		case 629:
		{
			MimicCondition mimicCondition = new MimicCondition();
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)mimicCondition, ModContent.ItemType<FakeCoin>(), 20, 1, 1, 1));
			if (ThoriumConfigServer.Instance.donatorOther.toggleProofofAvarice)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)mimicCondition, ModContent.ItemType<ProofAvarice>(), 50, 1, 1, 1));
			}
			break;
		}
		case 494:
		case 495:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<CrawdadClaw>(), 20, 1, 1));
			break;
		case 496:
		case 497:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GiantShellSpine>(), 20, 1, 1));
			break;
		case 498:
		case 499:
		case 500:
		case 501:
		case 502:
		case 503:
		case 504:
		case 505:
		case 506:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SalamanderEye>(), 20, 1, 1));
			break;
		case 61:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Talon>(), 1, 1, 2));
			break;
		case 530:
		case 531:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EbonyTail>(), 20, 1, 1));
			break;
		case 147:
		case 161:
		case 167:
		case 169:
		case 218:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<IcyShard>(), 2, 1, 2));
			break;
		case 150:
		case 184:
		case 185:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<IcyShard>(), 1, 1, 2));
			break;
		case 67:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(275, 4, 1, 1));
			break;
		case 221:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(2626, 1, 1, 1));
			break;
		case 220:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(2625, 1, 1, 1));
			break;
		case 254:
		case 255:
		case 256:
		case 257:
		case 258:
		case 259:
		case 260:
		case 634:
		case 635:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<CeruleanMorel>(), 1, 1, 2, 1));
			break;
		case 164:
		case 165:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<IncubatedEgg>(), 12, 1, 1));
			break;
		case 482:
		case 483:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<GraniteEnergyCore>(), 1, 1, 1, 1));
			break;
		case 481:
			if (dropsModelGun)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ModelGun>(), 100, 1, 1));
			}
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<BronzeAlloyFragments>(), 1, 1, 2, 1));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<OlympicTorch>(), 25, 1, 1, 1));
			break;
		case 480:
			if (dropsModelGun)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ModelGun>(), 20, 1, 1));
			}
			break;
		case 48:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(320, 2, 1, 2));
			break;
		case 87:
		case 88:
		case 89:
		case 90:
		case 91:
		case 92:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<CloudyChewToy>(), 20, 1, 1));
			break;
		case 153:
			if (ThoriumConfigServer.Instance.donatorOther.toggleTortleScute)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TortleScute>(), 40, 1, 1));
			}
			goto case 157;
		case 157:
		case 175:
		case 176:
		case 205:
		case 236:
		case 237:
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new CommonDrop(ModContent.ItemType<BioMatter>(), 20, 1, 1, 3));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ColeopteraKeepsake>(), 300, 1, 1));
			break;
		case 226:
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleSpearmint)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DownedPlantera(), ModContent.ItemType<Spearmint>(), 50, 1, 1, 1));
			}
			if (ThoriumConfigServer.Instance.donatorAccessories.toggleSerpentShield)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DownedPlantera(), ModContent.ItemType<SerpentShield>(), 50, 1, 1, 1));
			}
			goto case 198;
		case 198:
		case 199:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DownedPlantera(), ModContent.ItemType<SolarPebble>(), 2, 1, 2, 1));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DownedPlantera(), 2766, 4, 1, 1, 1));
			break;
		case 32:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpiritDroplet>(), 4, 1, 3));
			break;
		case 34:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpiritDroplet>(), 4, 1, 3));
			if (ThoriumConfigServer.Instance.donatorOther.toggleSpectralFang)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpectralFang>(), 40, 1, 1));
			}
			break;
		case 71:
			if (dropsCorrodlingStaff)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DownedPlantera(), ModContent.ItemType<CorrodlingStaff>(), 5, 1, 1, 1));
			}
			break;
		case 293:
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleLaunchJumper)
			{
				IItemDropRule launchJumperRule = ItemDropRule.Common(ModContent.ItemType<LaunchJumper>(), 25, 1, 1);
				Chains.OnSuccess(launchJumperRule, ItemDropRule.Common(771, 1, 20, 25), true);
				((NPCLoot)(ref npcLoot)).Add(launchJumperRule);
			}
			goto case 291;
		case 291:
		case 292:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DarkMatter>(), 2, 1, 3));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ProximityMine>(), 4, 50, 75));
			break;
		case 281:
		case 282:
		case 283:
		case 284:
		case 285:
		case 286:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DarkMatter>(), 2, 1, 3));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GatewayGlass>(), 30, 1, 1));
			break;
		case 287:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DarkMatter>(), 1, 2, 5));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TechniqueShadowClone>(), 20, 1, 1));
			break;
		case 290:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HolyKnightsAlloy>(), 1, 3, 5));
			break;
		case 288:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GhostlyGrapple>(), 35, 1, 1));
			break;
		case 39:
		case 40:
		case 41:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpineBreaker>(), 12, 1, 1));
			break;
		case 62:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<DemonTongue>(), 20, 1, 1, 1));
			break;
		case 66:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<DemonTongue>(), 40, 1, 1, 3));
			break;
		case 156:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<DemonTongue>(), 10, 1, 1, 1));
			break;
		case 75:
		case 80:
		case 86:
		case 122:
		case 244:
		case 527:
			if (ThoriumConfigServer.Instance.donatorOther.toggleDelectableNut)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DelectableNut>(), 70, 1, 1));
			}
			break;
		case 489:
		case 490:
		case 620:
		case 621:
		case 622:
		case 623:
		{
			LeadingConditionRule notStatueRule = new LeadingConditionRule((IItemDropRuleCondition)new IsBloodMoonAndNotFromStatue());
			Chains.OnSuccess((IItemDropRule)(object)notStatueRule, ItemDropRule.Common(ModContent.ItemType<Blood>(), 5, 1, 1), false);
			Chains.OnSuccess((IItemDropRule)(object)notStatueRule, ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<BloodCell>(), 4, 1, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notStatueRule);
			break;
		}
		case 618:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<HemogoblinSharkToothNecklace>(), 2, 1));
			break;
		case 158:
		case 159:
			if (ThoriumConfigServer.Instance.donatorOther.toggleGarlicBread)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GarlicBread>(), 100, 1, 1));
			}
			break;
		case 162:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TeslaDefibrillator>(), 40, 1, 1));
			break;
		case 466:
			if (dropsFireAxe)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<FireAxe>(), 30, 1, 1));
			}
			break;
		case 166:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SwampSpike>(), 40, 1, 1));
			break;
		case 477:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BrokenHeroFragment>(), 1, 1, 3));
			break;
		case 26:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GoblinWarpipe>(), 20, 1, 1));
			goto case 27;
		case 29:
			if (ThoriumConfigServer.Instance.donatorOther.toggleDarkGate)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DarkGate>(), 20, 1, 1));
			}
			goto case 27;
		case 27:
		case 28:
		case 111:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<YewWood>(), 2, 4, 8));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new IsHardmode(), ModContent.ItemType<ShadowPurgeCaltrop>(), 2, 5, 15, 1));
			break;
		case 471:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<ShadowflameWarhorn>(), 6, 3));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ShadowTippedJavelin>(), 1, 75, 100));
			break;
		case 214:
		case 215:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DeadEyePatch>(), 25, 1, 1));
			break;
		case 216:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<CaptainsPoniard>(), 2, 75, 100));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BountyBanner>(), 10, 1, 1));
			break;
		case 491:
		{
			LeadingConditionRule notExpertRule15 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule15);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule15);
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<FlyingDutchmanTreasureBag>()));
			break;
		}
		case 144:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BackStabber>(), 40, 1, 1));
			goto case 145;
		case 143:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TommyGun>(), 20, 1, 1));
			goto case 145;
		case 145:
			if (npc.type == 145)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LegionOrnament>(), 3, 75, 100));
			}
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HailBomber>(), 40, 1, 1));
			break;
		case 325:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<PaganGrasp>(), 10, 1, 1));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DarkEffigy>(), 10, 1, 1));
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleCharonsBeacon)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<CharonsBeacon>(), 10, 1, 1));
			}
			break;
		case 327:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Witchblade>(), 10, 1, 1));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SnackLantern>(), 5, 1, 1));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HauntingBassDrum>(), 10, 1, 1));
			break;
		case 343:
		case 352:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Permafrost>(), 1, 5, 15));
			break;
		case 344:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ChristmasCheer>(), 15, 1, 1));
			break;
		case 346:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<JingleBells>(), 10, 4));
			break;
		case 345:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SoftServeSunderer>(), 3, 75, 100));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Cryotherapy>(), 10, 1, 1));
			goto case 343;
		case 386:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<VoltModule>(), 20, 1, 1));
			break;
		case 383:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ShieldDroneBeacon>(), 25, 1, 1));
			if (ThoriumConfigServer.Instance.donatorOther.toggleCellReconstructor)
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<CellReconstructor>(), 25, 1, 1));
			}
			break;
		case 520:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ElectroRebounder>(), 2, 50, 75));
			break;
		case 395:
		{
			LeadingConditionRule notExpertRule14 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule14);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule14);
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<MartianSaucerTreasureBag>()));
			break;
		}
		case 564:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<DarkMageTreasureBag>()));
			break;
		case 565:
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.DropNothing(), (IItemDropRule)new DropLocalPerClientAndResetsNPCMoneyTo0(ModContent.ItemType<DarkMageTreasureBag>(), 4, 1, 1, (IItemDropRuleCondition)null)));
			break;
		case 576:
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<OgreTreasureBag>()));
			break;
		case 577:
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.DropNothing(), (IItemDropRule)new DropLocalPerClientAndResetsNPCMoneyTo0(ModContent.ItemType<OgreTreasureBag>(), 4, 1, 1, (IItemDropRuleCondition)null)));
			break;
		case 551:
		{
			LeadingConditionRule notExpertRule13 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule13);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule13);
			break;
		}
		case 422:
		case 493:
		case 507:
		case 517:
		{
			LeadingConditionRule notExpertRule12 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			LeadingConditionRule isExpertRule = new LeadingConditionRule((IItemDropRuleCondition)(object)isExpert);
			int whiteDwarfFragmentItem = ModContent.ItemType<WhiteDwarfFragment>();
			int celestialFragmentItem = ModContent.ItemType<CelestialFragment>();
			int shootingStarFragmentItem = ModContent.ItemType<ShootingStarFragment>();
			Parameters dropParametersNormal = new Parameters
			{
				ChanceNumerator = 1,
				ChanceDenominator = 1,
				MinimumItemDropsCount = 3,
				MaximumItemDropsCount = 5,
				MinimumStackPerChunkBase = 1,
				MaximumStackPerChunkBase = 3
			};
			Parameters val = dropParametersNormal;
			val.MaximumStackPerChunkBase = 4;
			val.BonusMinDropsPerChunkPerPlayer = 1;
			val.BonusMaxDropsPerChunkPerPlayer = 1;
			Parameters dropParametersExpert = val;
			Chains.OnSuccess((IItemDropRule)(object)isExpertRule, (IItemDropRule)new DropOneByOne(whiteDwarfFragmentItem, dropParametersExpert), false);
			Chains.OnSuccess((IItemDropRule)(object)notExpertRule12, (IItemDropRule)new DropOneByOne(whiteDwarfFragmentItem, dropParametersNormal), false);
			Chains.OnSuccess((IItemDropRule)(object)isExpertRule, (IItemDropRule)new DropOneByOne(celestialFragmentItem, dropParametersExpert), false);
			Chains.OnSuccess((IItemDropRule)(object)notExpertRule12, (IItemDropRule)new DropOneByOne(celestialFragmentItem, dropParametersNormal), false);
			Chains.OnSuccess((IItemDropRule)(object)isExpertRule, (IItemDropRule)new DropOneByOne(shootingStarFragmentItem, dropParametersExpert), false);
			Chains.OnSuccess((IItemDropRule)(object)notExpertRule12, (IItemDropRule)new DropOneByOne(shootingStarFragmentItem, dropParametersNormal), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)isExpertRule);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule12);
			break;
		}
		case 50:
		{
			LeadingConditionRule notExpertRule11 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule11);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule11);
			break;
		}
		case 13:
		case 14:
		case 15:
		{
			LeadingConditionRule eowNotExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new LegacyHack_IsBossAndNotExpert());
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)eowNotExpertRule);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)eowNotExpertRule);
			break;
		}
		case 266:
		{
			LeadingConditionRule notExpertRule10 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule10);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule10);
			break;
		}
		case 222:
		{
			LeadingConditionRule notExpertRule9 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule9);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule9);
			break;
		}
		case 35:
		{
			LeadingConditionRule notExpertRule8 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule8);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule8);
			break;
		}
		case 113:
		{
			LeadingConditionRule notExpertRule7 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule7);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule7);
			break;
		}
		case 125:
		case 126:
		{
			LeadingConditionRule notExpertRule6 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			LeadingConditionRule missingTwinRule = new LeadingConditionRule((IItemDropRuleCondition)new MissingTwin());
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)missingTwinRule);
			Chains.OnSuccess((IItemDropRule)(object)notExpertRule6, (IItemDropRule)(object)missingTwinRule, false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule6);
			break;
		}
		case 127:
		case 134:
		{
			LeadingConditionRule notExpertRule5 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule5);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule5);
			break;
		}
		case 262:
		{
			LeadingConditionRule notExpertRule4 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule4);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule4);
			break;
		}
		case 370:
		{
			LeadingConditionRule notExpertRule3 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule3);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule3);
			break;
		}
		case 439:
		{
			LeadingConditionRule notExpertRule2 = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule2);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule2);
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<LunaticCultistTreasureBag>()));
			break;
		}
		case 398:
		{
			LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)(object)notExpert);
			SharedBossLootSystem.AggregateRulesFromBoss(npc.type, (IItemDropRule)(object)notExpertRule);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
			break;
		}
		}
	}

	public static void CommonBatLoot(NPCLoot npcLoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsUp(), 5097, 100, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsNotUp(), 5097, 250, 1, 1, 1));
	}

	public static void CommonPreHMEvilLoot(NPCLoot npcLoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsUp(), 5091, 500, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsNotUp(), 5091, 1500, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsUp(), 5094, 100, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsNotUp(), 5094, 525, 1, 1, 1));
	}

	public static void CommonHMEvilLoot(NPCLoot npcLoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsUp(), 5091, 500, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new DontStarveIsNotUp(), 5091, 1500, 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(996, 200, 1, 1));
	}

	public static void CommonMarbleLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.OneFromOptions(7, new int[3] { 3187, 3188, 3189 }));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(118, 25, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4029, 50, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4463, 20, 1, 1));
		if (ThoriumConfigServer.Instance.donatorOther.toggleModelGun)
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ModelGun>(), 100, 1, 1));
		}
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<BronzeAlloyFragments>(), 1, 1, 2, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<OlympicTorch>(), 25, 1, 1, 1));
	}

	public static void CommonGraniteLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3086, 1, 5, 10));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3109, 30, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4036, 50, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4400, 20, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<GraniteEnergyCore>(), 1, 1, 1, 1));
	}
}
