using System;
using CalamityBardHealer.Items;
using CalamityMod;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace CalamityBardHealer;

public class TreasureBags : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityMod");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (!(((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "CalamityMod"))
		{
			goto IL_0278;
		}
		ModItem modItem2 = item.ModItem;
		if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "AstralCrate"))
		{
			ModItem modItem3 = item.ModItem;
			if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "AquaticScourgeBag"))
			{
				ModItem modItem4 = item.ModItem;
				if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "DesertScourgeBag"))
				{
					ModItem modItem5 = item.ModItem;
					if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "CrabulonBag"))
					{
						ModItem modItem6 = item.ModItem;
						if (!(((modItem6 != null) ? ((ModType)modItem6).Name : null) == "HiveMindBag"))
						{
							ModItem modItem7 = item.ModItem;
							if (!(((modItem7 != null) ? ((ModType)modItem7).Name : null) == "PerforatorBag"))
							{
								ModItem modItem8 = item.ModItem;
								if (!(((modItem8 != null) ? ((ModType)modItem8).Name : null) == "SlimeGodBag"))
								{
									ModItem modItem9 = item.ModItem;
									if (!(((modItem9 != null) ? ((ModType)modItem9).Name : null) == "CryogenBag"))
									{
										ModItem modItem10 = item.ModItem;
										if (!(((modItem10 != null) ? ((ModType)modItem10).Name : null) == "AstrumAureusBag"))
										{
											ModItem modItem11 = item.ModItem;
											if (!(((modItem11 != null) ? ((ModType)modItem11).Name : null) == "LeviathanBag"))
											{
												ModItem modItem12 = item.ModItem;
												if (!(((modItem12 != null) ? ((ModType)modItem12).Name : null) == "CalamitasCloneBag"))
												{
													ModItem modItem13 = item.ModItem;
													if (!(((modItem13 != null) ? ((ModType)modItem13).Name : null) == "PlaguebringerGoliathBag"))
													{
														ModItem modItem14 = item.ModItem;
														if (!(((modItem14 != null) ? ((ModType)modItem14).Name : null) == "RavagerBag"))
														{
															ModItem modItem15 = item.ModItem;
															if (!(((modItem15 != null) ? ((ModType)modItem15).Name : null) == "ProvidenceBag"))
															{
																ModItem modItem16 = item.ModItem;
																if (!(((modItem16 != null) ? ((ModType)modItem16).Name : null) == "PolterghastBag"))
																{
																	ModItem modItem17 = item.ModItem;
																	if (!(((modItem17 != null) ? ((ModType)modItem17).Name : null) == "OldDukeBag"))
																	{
																		ModItem modItem18 = item.ModItem;
																		if (!(((modItem18 != null) ? ((ModType)modItem18).Name : null) == "DevourerofGodsBag"))
																		{
																			ModItem modItem19 = item.ModItem;
																			if (!(((modItem19 != null) ? ((ModType)modItem19).Name : null) == "YharonBag"))
																			{
																				goto IL_0278;
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_02fa;
		IL_02fa:
		return true;
		IL_0278:
		ModItem modItem20 = item.ModItem;
		if (((modItem20 != null) ? ((ModType)modItem20).Mod.Name : null) == "InfernumMode")
		{
			ModItem modItem21 = item.ModItem;
			if (((modItem21 != null) ? ((ModType)modItem21).Name : null) == "BereftVassalBossBag")
			{
				goto IL_02fa;
			}
		}
		ModItem modItem22 = item.ModItem;
		if (((modItem22 != null) ? ((ModType)modItem22).Mod.Name : null) == "CalamityHunt")
		{
			ModItem modItem23 = item.ModItem;
			if (modItem23 == null)
			{
				return false;
			}
			return ((ModType)modItem23).Name.StartsWith("Treasure");
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "AstralCrate")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null)
				{
					foreach (IItemDropRuleChainAttempt chainedRule in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule.RuleToChain;
						OneFromOptionsDropRule val2 = (OneFromOptionsDropRule)(object)((ruleToChain is OneFromOptionsDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.dropIds.Length + 1;
							Array.Resize(ref val2.dropIds, num);
							val2.dropIds[num - 1] = ModContent.ItemType<StarCluster>();
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "AquaticScourgeBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<CottonMouth>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "DesertScourgeBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<DryMouth>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem4 = item.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "CrabulonBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<HyphaeBaton>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<InfestedCastanet>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "HiveMindBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<FilthyFlute>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "PerforatorBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<Violince>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem7 = item.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "SlimeGodBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<ReturntoSludge>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<GelatinTherapy>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem8 = item.ModItem;
		if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "CryogenBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<SchoolNurse>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<ArcticReinforcement>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem9 = item.ModItem;
		if (((modItem9 != null) ? ((ModType)modItem9).Name : null) == "AstrumAureusBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<Trinity>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<InterstellarShredder>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem10 = item.ModItem;
		if (((modItem10 != null) ? ((ModType)modItem10).Name : null) == "LeviathanBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					if (ModContent.GetInstance<BalanceConfig>().convertItems)
					{
						val.stacks[2] = WeightedItemStack.op_Implicit(ModContent.ItemType<AnahitasArpeggio>());
					}
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<TidalForce>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem11 = item.ModItem;
		if (((modItem11 != null) ? ((ModType)modItem11).Name : null) == "CalamitasCloneBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<FireHazard>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem12 = item.ModItem;
		if (((modItem12 != null) ? ((ModType)modItem12).Name : null) == "PlaguebringerGoliathBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 3;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 3] = WeightedItemStack.op_Implicit(ModContent.ItemType<SARS>());
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<OmnicidesLaw>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<FlightoftheGoliath>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem13 = item.ModItem;
		if (((modItem13 != null) ? ((ModType)modItem13).Name : null) == "RavagerBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<SoulSplicer>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem14 = item.ModItem;
		if (((modItem14 != null) ? ((ModType)modItem14).Name : null) == "BereftVassalBossBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<DustDevilDrums>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<DesertedDrugDeal>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem15 = item.ModItem;
		if (((modItem15 != null) ? ((ModType)modItem15).Name : null) == "ProvidenceBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 1;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<Transfiguration>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem16 = item.ModItem;
		if (((modItem16 != null) ? ((ModType)modItem16).Name : null) == "PolterghastBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 3;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 3] = WeightedItemStack.op_Implicit(ModContent.ItemType<DeathAdder>());
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<FeralKeytar>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<PurgatoriumPandemonium>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem17 = item.ModItem;
		if (((modItem17 != null) ? ((ModType)modItem17).Name : null) == "OldDukeBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<IrradiatedKusarigama>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<OldDukesWisdom>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem18 = item.ModItem;
		if (((modItem18 != null) ? ((ModType)modItem18).Name : null) == "DevourerofGodsBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<MilkyWay>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<SavingGrace>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem19 = item.ModItem;
		if (((modItem19 != null) ? ((ModType)modItem19).Name : null) == "YharonBag")
		{
			((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				AllOptionsAtOnceWithPityDropRule val = (AllOptionsAtOnceWithPityDropRule)(object)((rule is AllOptionsAtOnceWithPityDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.stacks.Length + 2;
					Array.Resize(ref val.stacks, num);
					val.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<PhoenicianBeak>());
					val.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<DoomsdayCatharsis>());
				}
				return false;
			}, false);
			return;
		}
		ModItem modItem20 = item.ModItem;
		if (!(((modItem20 != null) ? ((ModType)modItem20).Name : null) == "TreasureBucket"))
		{
			ModItem modItem21 = item.ModItem;
			if (!(((modItem21 != null) ? ((ModType)modItem21).Name : null) == "TreasureTrunk"))
			{
				return;
			}
		}
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HarmonyoftheOldGod>(), 3, 1, 1));
		((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TimesOldRoman>(), 3, 1, 1));
	}
}
