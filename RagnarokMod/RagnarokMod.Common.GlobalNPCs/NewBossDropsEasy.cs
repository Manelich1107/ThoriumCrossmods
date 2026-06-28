using System;
using CalamityMod;
using CalamityMod.Items.SummonItems;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.NPCs.AstrumAureus;
using CalamityMod.NPCs.AstrumDeus;
using CalamityMod.NPCs.BrimstoneElemental;
using CalamityMod.NPCs.CalClone;
using CalamityMod.NPCs.Crabulon;
using CalamityMod.NPCs.DesertScourge;
using CalamityMod.NPCs.ExoMechs.Apollo;
using CalamityMod.NPCs.ExoMechs.Ares;
using CalamityMod.NPCs.ExoMechs.Thanatos;
using CalamityMod.NPCs.HiveMind;
using CalamityMod.NPCs.Leviathan;
using CalamityMod.NPCs.OldDuke;
using CalamityMod.NPCs.Perforator;
using CalamityMod.NPCs.Polterghast;
using CalamityMod.NPCs.ProfanedGuardians;
using CalamityMod.NPCs.Providence;
using CalamityMod.NPCs.Ravager;
using CalamityMod.NPCs.SlimeGod;
using CalamityMod.NPCs.SulphurousSea;
using CalamityMod.NPCs.SupremeCalamitas;
using CalamityMod.NPCs.Yharon;
using RagnarokMod.Common.Configs;
using RagnarokMod.Items.BardItems.Accessories;
using RagnarokMod.Items.BardItems.CalamityOverrides;
using RagnarokMod.Items.BardItems.Percussion;
using RagnarokMod.Items.BardItems.String;
using RagnarokMod.Items.BardItems.Wind;
using RagnarokMod.Items.HealerItems.Accessories;
using RagnarokMod.Items.HealerItems.CalamityOverrides;
using RagnarokMod.Items.HealerItems.Other;
using RagnarokMod.Items.HealerItems.Scythes;
using RagnarokMod.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.NPCs.BossBoreanStrider;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.NPCs.BossFallenBeholder;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossViscount;

namespace RagnarokMod.Common.GlobalNPCs;

public class NewBossDropsEasy : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == ModContent.NPCType<TheGrandThunderBird>() || npc.type == ModContent.NPCType<Viscount>() || npc.type == ModContent.NPCType<QueenJellyfish>() || npc.type == ModContent.NPCType<StarScouter>() || npc.type == ModContent.NPCType<BelchingCoral>() || npc.type == ModContent.NPCType<GraniteEnergyStorm>() || npc.type == ModContent.NPCType<BuriedChampion>() || npc.type == ModContent.NPCType<BoreanStrider>() || npc.type == ModContent.NPCType<FallenBeholder>() || npc.type == ModContent.NPCType<PerforatorHive>() || npc.type == ModContent.NPCType<CalamitasClone>() || npc.type == ModContent.NPCType<Providence>() || npc.type == ModContent.NPCType<ForgottenOne>() || npc.type == ModContent.NPCType<AstrumDeusHead>() || npc.type == ModContent.NPCType<Polterghast>() || npc.type == ModContent.NPCType<OldDuke>() || npc.type == ModContent.NPCType<SupremeCalamitas>() || npc.type == ModContent.NPCType<Yharon>() || npc.type == ModContent.NPCType<BrimstoneElemental>() || npc.type == ModContent.NPCType<DesertScourgeHead>() || npc.type == ModContent.NPCType<Anahita>() || npc.type == ModContent.NPCType<Leviathan>() || npc.type == ModContent.NPCType<ProfanedGuardianHealer>() || npc.type == ModContent.NPCType<SlimeGodCore>() || npc.type == ModContent.NPCType<RavagerBody>() || npc.type == ModContent.NPCType<Crabulon>() || npc.type == ModContent.NPCType<ThanatosHead>() || npc.type == ModContent.NPCType<AresBody>() || npc.type == ModContent.NPCType<Apollo>();
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Expected O, but got Unknown
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Expected O, but got Unknown
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Expected O, but got Unknown
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Expected O, but got Unknown
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Expected O, but got Unknown
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Expected O, but got Unknown
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Expected O, but got Unknown
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected O, but got Unknown
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected O, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected O, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected O, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected O, but got Unknown
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Expected O, but got Unknown
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected O, but got Unknown
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected O, but got Unknown
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Expected O, but got Unknown
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Expected O, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected O, but got Unknown
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected O, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Expected O, but got Unknown
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Expected O, but got Unknown
		if (npc.type == ModContent.NPCType<TheGrandThunderBird>())
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StormFeather>(), 1, 1, 1));
		}
		if (npc.type == ModContent.NPCType<QueenJellyfish>())
		{
			LeadingConditionRule notExpert = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert, ItemDropRule.Common(ModContent.ItemType<QueenJelly>(), 1, 4, 16), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert);
		}
		if (npc.type == ModContent.NPCType<StarScouter>())
		{
			LeadingConditionRule notExpert2 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert2, ItemDropRule.Common(ModContent.ItemType<StrangeAlienMotherBoard>(), 1, 4, 6), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert2);
		}
		if (npc.type == ModContent.NPCType<GraniteEnergyStorm>())
		{
			LeadingConditionRule notExpert3 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert3, ItemDropRule.Common(ModContent.ItemType<EmpoweredGranite>(), 1, 3, 6), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert3);
		}
		if (npc.type == ModContent.NPCType<BuriedChampion>())
		{
			LeadingConditionRule notExpert4 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert4, ItemDropRule.Common(ModContent.ItemType<EnchantedMarble>(), 1, 3, 6), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert4);
		}
		if (npc.type == ModContent.NPCType<BoreanStrider>())
		{
			LeadingConditionRule notExpert5 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert5, ItemDropRule.Common(ModContent.ItemType<StriderFang>(), 1, 5, 5), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert5);
		}
		if (npc.type == ModContent.NPCType<FallenBeholder>())
		{
			LeadingConditionRule notExpert6 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert6, ItemDropRule.Common(ModContent.ItemType<VoidseerPearl>(), 1, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert6);
		}
		if (npc.type == ModContent.NPCType<ForgottenOne>())
		{
			LeadingConditionRule notExpert7 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert7, ItemDropRule.Common(ModContent.ItemType<EldritchShellFragment>(), 1, 1, 3), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert7);
		}
		if (npc.type == ModContent.NPCType<PerforatorHive>())
		{
			LeadingConditionRule notExpert8 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert8, ItemDropRule.Common(ModContent.ItemType<EquivalentExchange>(), 4, 1, 1), false);
			Chains.OnSuccess((IItemDropRule)(object)notExpert8, ItemDropRule.Common(ModContent.ItemType<Shredder>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert8);
		}
		if (npc.type == ModContent.NPCType<CalamitasClone>())
		{
			LeadingConditionRule notExpert9 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert9, ItemDropRule.Common(ModContent.ItemType<CalamityBell>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert9);
		}
		if (npc.type == ModContent.NPCType<Polterghast>())
		{
			LeadingConditionRule notExpert10 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert10, ItemDropRule.Common(ModContent.ItemType<PhantasmalEdge>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert10);
		}
		if (npc.type == ModContent.NPCType<OldDuke>())
		{
			LeadingConditionRule notExpert11 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert11, ItemDropRule.Common(ModContent.ItemType<Virusprayer>(), 4, 1, 1), false);
			Chains.OnSuccess((IItemDropRule)(object)notExpert11, ItemDropRule.Common(ModContent.ItemType<ToxicWaves>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert11);
		}
		if (npc.type == ModContent.NPCType<SupremeCalamitas>())
		{
			LeadingConditionRule notExpert12 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert12, ItemDropRule.Common(ModContent.ItemType<Lamentation>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert12);
		}
		if (npc.type == ModContent.NPCType<Yharon>())
		{
			LeadingConditionRule notExpert13 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert13, ItemDropRule.Common(ModContent.ItemType<DragonForce>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert13);
		}
		if (npc.type == ModContent.NPCType<BrimstoneElemental>())
		{
			LeadingConditionRule notExpert14 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert14, ItemDropRule.Common(ModContent.ItemType<BrimScythe>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert14);
		}
		if (npc.type == ModContent.NPCType<DesertScourgeHead>())
		{
			LeadingConditionRule notExpert15 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert15, ItemDropRule.Common(ModContent.ItemType<ScourgesFrets>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert15);
		}
		if (npc.type == ModContent.NPCType<HiveMind>())
		{
			LeadingConditionRule notExpert16 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert16, ItemDropRule.Common(ModContent.ItemType<InfectedOcarina>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert16);
		}
		if (npc.type == ModContent.NPCType<Crabulon>())
		{
			LeadingConditionRule notExpert17 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert17, ItemDropRule.Common(ModContent.ItemType<FungalCastanets>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert17);
		}
		if (npc.type == ModContent.NPCType<AstrumAureus>())
		{
			LeadingConditionRule notExpert18 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert18, ItemDropRule.Common(ModContent.ItemType<StellarRiff>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert18);
		}
		if (npc.type == ModContent.NPCType<RavagerBody>())
		{
			LeadingConditionRule notExpert19 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert19, ItemDropRule.Common(ModContent.ItemType<Splattercannon>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert19);
		}
		if (npc.type == ModContent.NPCType<Viscount>())
		{
		}
		if (npc.type == ModContent.NPCType<BelchingCoral>())
		{
			LeadingConditionRule notExpert20 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			if (ModContent.GetInstance<ModCompatConfig>().item_deduplication_mode == CalamityBardHealer_selection_mode.Ragnarok)
			{
				Chains.OnSuccess((IItemDropRule)(object)notExpert20, ItemDropRule.Common(ModContent.ItemType<BelchingSaxophoneOverride>(), 10, 1, 1), false);
				Mod CalamityBardHealer = default(Mod);
				if (ModLoader.TryGetMod("CalamityBardHealer", ref CalamityBardHealer))
				{
					try
					{
						((NPCLoot)(ref npcLoot)).Remove(ItemDropRule.Common(CalamityBardHealer.Find<ModItem>("BelchingSaxophone").Type, 1, 1, 1));
					}
					catch
					{
						Mod ragnarok = (Mod)(object)ModContent.GetInstance<RagnarokMod>();
						ragnarok.Logger.Error((object)"Ragnarok Error: Failed to remove CalamityBardHealer BelchingSaxophone from npcLoot");
					}
				}
			}
			else if (ModContent.GetInstance<ModCompatConfig>().item_deduplication_mode == CalamityBardHealer_selection_mode.Off)
			{
				Chains.OnSuccess((IItemDropRule)(object)notExpert20, ItemDropRule.Common(ModContent.ItemType<BelchingSaxophoneOverride>(), 10, 1, 1), false);
			}
			((NPCLoot)(ref npcLoot)).Remove(ItemDropRule.Common(ModContent.ItemType<BelchingSaxophone>(), 10, 1, 1));
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert20);
		}
		if (npc.type == ModContent.NPCType<AstrumDeusHead>())
		{
			LeadingConditionRule lastWorm = DropHelper.DefineConditionalDropSet((ILoot)(object)npcLoot, (Func<DropAttemptInfo, bool>)((DropAttemptInfo info) => !AstrumDeusHead.ShouldNotDropThings(info.npc)));
			Chains.OnSuccess((IItemDropRule)(object)lastWorm, (IItemDropRule)(object)DropHelper.NormalVsExpertQuantity(ModContent.ItemType<CelestialFragment>(), 1, 16, 24, 20, 32), false);
			Chains.OnSuccess((IItemDropRule)(object)lastWorm, (IItemDropRule)(object)DropHelper.NormalVsExpertQuantity(ModContent.ItemType<ShootingStarFragment>(), 1, 16, 24, 20, 32), false);
			Chains.OnSuccess((IItemDropRule)(object)lastWorm, (IItemDropRule)(object)DropHelper.NormalVsExpertQuantity(ModContent.ItemType<WhiteDwarfFragment>(), 1, 16, 24, 20, 32), false);
		}
		if (npc.type == ModContent.NPCType<ProfanedGuardianHealer>())
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				CommonDrop val = (CommonDrop)(object)((rule is CommonDrop) ? rule : null);
				return val != null && val.itemId == ModContent.ItemType<RelicOfConvergence>();
			}, true);
			DropHelper.Add((ILoot)(object)npcLoot, ModContent.ItemType<RelicOfConvergenceOverride>(), 4, 1, 1);
		}
		if (npc.type == ModContent.NPCType<Providence>())
		{
			LeadingConditionRule notExpert21 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert21, ItemDropRule.Common(ModContent.ItemType<ProfanedBell>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert21);
			if (ModContent.GetInstance<BossProgressionConfig>().RuneOfKos)
			{
				IItemDropRule itemDrop = ItemDropRule.Common(ModContent.ItemType<MarkofProvidence>(), 1, 1, 1);
				bool waitingForChange = true;
				while (waitingForChange && DownedBossSystem.downedProvidence)
				{
					foreach (IItemDropRule item in ((NPCLoot)(ref npcLoot)).Get(true))
					{
						if (item == itemDrop)
						{
							((NPCLoot)(ref npcLoot)).Remove(item);
							waitingForChange = false;
							break;
						}
					}
				}
			}
		}
		if (npc.type == ModContent.NPCType<Leviathan>())
		{
			LeadingConditionRule notExpert22 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			LeadingConditionRule lastAlive = (LeadingConditionRule)Chains.OnSuccess((IItemDropRule)(object)notExpert22, (IItemDropRule)(object)DropHelper.DefineConditionalDropSet((ILoot)(object)npcLoot, (Func<bool>)Leviathan.LastAnLStanding), false);
			Chains.OnSuccess((IItemDropRule)(object)lastAlive, ItemDropRule.Common(ModContent.ItemType<LeviathanHeart>(), 4, 1, 1), false);
			Chains.OnSuccess((IItemDropRule)(object)lastAlive, ItemDropRule.Common(ModContent.ItemType<SirenScale>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert22);
		}
		if (npc.type == ModContent.NPCType<SlimeGodCore>())
		{
			LeadingConditionRule notExpert23 = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
			Chains.OnSuccess((IItemDropRule)(object)notExpert23, ItemDropRule.Common(ModContent.ItemType<CorroslimeBass>(), 4, 1, 1), false);
			Chains.OnSuccess((IItemDropRule)(object)notExpert23, ItemDropRule.Common(ModContent.ItemType<CrimslimeOboe>(), 4, 1, 1), false);
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpert23);
		}
		if (npc.type == ModContent.NPCType<AresBody>())
		{
			DefineRagnarokExoMechLoot(npc, npcLoot, 0);
		}
		if (npc.type == ModContent.NPCType<ThanatosHead>())
		{
			DefineRagnarokExoMechLoot(npc, npcLoot, 1);
		}
		if (npc.type == ModContent.NPCType<Apollo>())
		{
			DefineRagnarokExoMechLoot(npc, npcLoot, 2);
		}
	}

	public static void DefineRagnarokExoMechLoot(NPC npc, NPCLoot npcLoot, int mechType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		LeadingConditionRule mainDrops = DropHelper.DefineConditionalDropSet((ILoot)(object)npcLoot, (Func<bool>)AresBody.CanDropLoot);
		LeadingConditionRule normalOnly = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		DropHelper.Add(mainDrops, (IItemDropRule)(object)normalOnly, false);
		if (!Main.expertMode)
		{
			DropHelper.Add(normalOnly, ItemDropRule.ByCondition(DropHelper.If((Func<DropAttemptInfo, bool>)ThanatosLoot), ModContent.ItemType<ExecutionerMark05>(), 1, 1, 1, 1), false);
		}
		static bool ThanatosLoot(DropAttemptInfo info)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return info.npc.type == ModContent.NPCType<ThanatosHead>() || DownedBossSystem.downedThanatos;
		}
	}
}
