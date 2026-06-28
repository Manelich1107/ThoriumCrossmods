using System;
using System.Reflection;
using CalamityBardHealer.Items;
using CalamityMod;
using CalamityMod.NPCs.AstrumDeus;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.WhisperingSetQuotesHandler;

namespace CalamityBardHealer;

public class NPCDrops : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		ModNPC modNPC = npc.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Mod.Name : null) == "CalamityMod"))
		{
			goto IL_031d;
		}
		ModNPC modNPC2 = npc.ModNPC;
		if (!(((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "AstralProbe"))
		{
			ModNPC modNPC3 = npc.ModNPC;
			if (!(((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "BelchingCoral"))
			{
				ModNPC modNPC4 = npc.ModNPC;
				if (!(((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "GiantClam"))
				{
					ModNPC modNPC5 = npc.ModNPC;
					if (!(((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "Clam"))
					{
						ModNPC modNPC6 = npc.ModNPC;
						if (!(((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "AquaticScourgeHead"))
						{
							ModNPC modNPC7 = npc.ModNPC;
							if (!(((modNPC7 != null) ? ((ModType)modNPC7).Name : null) == "DesertScourgeHead"))
							{
								ModNPC modNPC8 = npc.ModNPC;
								if (!(((modNPC8 != null) ? ((ModType)modNPC8).Name : null) == "Crabulon"))
								{
									ModNPC modNPC9 = npc.ModNPC;
									if (!(((modNPC9 != null) ? ((ModType)modNPC9).Name : null) == "HiveMind"))
									{
										ModNPC modNPC10 = npc.ModNPC;
										if (!(((modNPC10 != null) ? ((ModType)modNPC10).Name : null) == "PerforatorHive"))
										{
											ModNPC modNPC11 = npc.ModNPC;
											if (!(((modNPC11 != null) ? ((ModType)modNPC11).Name : null) == "SlimeGodCore"))
											{
												ModNPC modNPC12 = npc.ModNPC;
												if (!(((modNPC12 != null) ? ((ModType)modNPC12).Name : null) == "Cryogen"))
												{
													ModNPC modNPC13 = npc.ModNPC;
													if (!(((modNPC13 != null) ? ((ModType)modNPC13).Name : null) == "AstrumAureus"))
													{
														ModNPC modNPC14 = npc.ModNPC;
														if (!(((modNPC14 != null) ? ((ModType)modNPC14).Name : null) == "AstrumDeusHead"))
														{
															ModNPC modNPC15 = npc.ModNPC;
															if (!(((modNPC15 != null) ? ((ModType)modNPC15).Name : null) == "CalamitasClone"))
															{
																ModNPC modNPC16 = npc.ModNPC;
																if (!(((modNPC16 != null) ? ((ModType)modNPC16).Name : null) == "Anahita"))
																{
																	ModNPC modNPC17 = npc.ModNPC;
																	if (!(((modNPC17 != null) ? ((ModType)modNPC17).Name : null) == "Leviathan"))
																	{
																		ModNPC modNPC18 = npc.ModNPC;
																		if (!(((modNPC18 != null) ? ((ModType)modNPC18).Name : null) == "PlaguebringerGoliath"))
																		{
																			ModNPC modNPC19 = npc.ModNPC;
																			if (!(((modNPC19 != null) ? ((ModType)modNPC19).Name : null) == "RavagerBody"))
																			{
																				ModNPC modNPC20 = npc.ModNPC;
																				if (!(((modNPC20 != null) ? ((ModType)modNPC20).Name : null) == "Providence"))
																				{
																					ModNPC modNPC21 = npc.ModNPC;
																					if (!(((modNPC21 != null) ? ((ModType)modNPC21).Name : null) == "Polterghast"))
																					{
																						ModNPC modNPC22 = npc.ModNPC;
																						if (!(((modNPC22 != null) ? ((ModType)modNPC22).Name : null) == "OldDuke"))
																						{
																							ModNPC modNPC23 = npc.ModNPC;
																							if (!(((modNPC23 != null) ? ((ModType)modNPC23).Name : null) == "DevourerofGodsHead"))
																							{
																								ModNPC modNPC24 = npc.ModNPC;
																								if (!(((modNPC24 != null) ? ((ModType)modNPC24).Name : null) == "Yharon"))
																								{
																									goto IL_031d;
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
						}
					}
				}
			}
		}
		goto IL_03a0;
		IL_03a0:
		return true;
		IL_031d:
		ModNPC modNPC25 = npc.ModNPC;
		if (((modNPC25 != null) ? ((ModType)modNPC25).Mod.Name : null) == "InfernumMode")
		{
			ModNPC modNPC26 = npc.ModNPC;
			if (((modNPC26 != null) ? ((ModType)modNPC26).Name : null) == "BereftVassal")
			{
				goto IL_03a0;
			}
		}
		ModNPC modNPC27 = npc.ModNPC;
		if (((modNPC27 != null) ? ((ModType)modNPC27).Mod.Name : null) == "CalamityHunt")
		{
			ModNPC modNPC28 = npc.ModNPC;
			return ((modNPC28 != null) ? ((ModType)modNPC28).Name : null) == "Goozma";
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		try
		{
			Mod calamity = ModLoader.GetMod("CalamityMod");
			MethodInfo a = typeof(WhisperingSetQuotesGlobalNPC).GetMethod("RegisterQuote", BindingFlags.Static | BindingFlags.NonPublic);
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("DesertScourgeHead").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.DesertScourge"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Crabulon").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Crabulon"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("HiveMind").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.HiveMind"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("PerforatorHive").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.PerforatorHive"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("SlimeGodCore").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.SlimeGod"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("AquaticScourgeHead").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.AquaticScourge"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Cryogen").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Cryogen"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Leviathan").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Leviathan"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Anahita").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Anahita"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("CalamitasClone").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.CalamitasClone"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("PlaguebringerGoliath").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.PlaguebringerGoliath"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("AstrumAureus").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.AstrumAureus"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("AstrumDeusHead").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.AstrumDeus"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("RavagerBody").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Ravager"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Providence").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Providence"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Polterghast").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Polterghast"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("OldDuke").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.OldDuke"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("DevourerofGodsHead").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.DevourerofGods"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == calamity.Find<ModNPC>("Yharon").Type),
				Language.GetText("Mods.CalamityBardHealer.WhisperingHood.Yharon"),
				false
			});
		}
		catch
		{
		}
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Expected O, but got Unknown
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Expected O, but got Unknown
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "AstralProbe")
		{
			DropHelper.AddIf((ILoot)(object)npcLoot, (Func<bool>)(() => DownedBossSystem.downedAstrumAureus), ModContent.ItemType<StarCluster>(), 7, 1, 1, true, (string)null);
			return;
		}
		ModNPC modNPC2 = npc.ModNPC;
		if (((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "BelchingCoral")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				CommonDrop val = (CommonDrop)(object)((rule is CommonDrop) ? rule : null);
				if (val != null && val.itemId == ((ModType)npc.ModNPC).Mod.Find<ModItem>("BelchingSaxophone").Type)
				{
					val.itemId = ModContent.ItemType<BelchingSaxophone>();
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC3 = npc.ModNPC;
		if (modNPC3 != null && ((ModType)modNPC3).Name.Contains("Clam"))
		{
			ModNPC modNPC4 = npc.ModNPC;
			if (modNPC4 != null && ((ModType)modNPC4).Name.Contains("Giant"))
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ScreamingClam>(), 2, 1, 1));
			}
			else
			{
				((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ScreamingClam>(), 7, 1, 1));
			}
			return;
		}
		ModNPC modNPC5 = npc.ModNPC;
		if (((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "AstrumDeusHead")
		{
			Mod thorium = default(Mod);
			if (!ModLoader.TryGetMod("ThoriumMod", ref thorium))
			{
				return;
			}
			try
			{
				LeadingConditionRule obj = DropHelper.DefineConditionalDropSet((ILoot)(object)npcLoot, (Func<DropAttemptInfo, bool>)((DropAttemptInfo info) => !AstrumDeusHead.ShouldNotDropThings(info.npc)));
				DropHelper.Add(obj, (IItemDropRule)(object)DropHelper.NormalVsExpertQuantity(thorium.Find<ModItem>("CelestialFragment").Type, 1, 16, 24, 20, 32), false);
				DropHelper.Add(obj, (IItemDropRule)(object)DropHelper.NormalVsExpertQuantity(thorium.Find<ModItem>("ShootingStarFragment").Type, 1, 16, 24, 20, 32), false);
				DropHelper.Add(obj, (IItemDropRule)(object)DropHelper.NormalVsExpertQuantity(thorium.Find<ModItem>("WhiteDwarfFragment").Type, 1, 16, 24, 20, 32), false);
				return;
			}
			catch
			{
				return;
			}
		}
		ModNPC modNPC6 = npc.ModNPC;
		if (((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "AquaticScourgeHead")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 1;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<CottonMouth>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC7 = npc.ModNPC;
		if (((modNPC7 != null) ? ((ModType)modNPC7).Name : null) == "DesertScourgeHead")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule2 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule2.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 1;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<DryMouth>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC8 = npc.ModNPC;
		if (((modNPC8 != null) ? ((ModType)modNPC8).Name : null) == "Crabulon")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule3 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule3.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 2;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<HyphaeBaton>());
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<InfestedCastanet>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC9 = npc.ModNPC;
		if (((modNPC9 != null) ? ((ModType)modNPC9).Name : null) == "HiveMind")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule4 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule4.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 1;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<FilthyFlute>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC10 = npc.ModNPC;
		if (((modNPC10 != null) ? ((ModType)modNPC10).Name : null) == "PerforatorHive")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule5 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule5.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 1;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<Violince>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC11 = npc.ModNPC;
		if (((modNPC11 != null) ? ((ModType)modNPC11).Name : null) == "SlimeGodCore")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule6 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule6.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 2;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<ReturntoSludge>());
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<GelatinTherapy>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC12 = npc.ModNPC;
		if (((modNPC12 != null) ? ((ModType)modNPC12).Name : null) == "Cryogen")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule7 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule7.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 2;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<SchoolNurse>());
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<ArcticReinforcement>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC13 = npc.ModNPC;
		if (((modNPC13 != null) ? ((ModType)modNPC13).Name : null) == "AstrumAureus")
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule8 in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule8.RuleToChain;
						AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.stacks.Length + 2;
							Array.Resize(ref val2.stacks, num);
							val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<Trinity>());
							val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<InterstellarShredder>());
							return false;
						}
					}
				}
				return false;
			}, false);
			return;
		}
		ModNPC modNPC14 = npc.ModNPC;
		if (!(((modNPC14 != null) ? ((ModType)modNPC14).Name : null) == "Anahita"))
		{
			ModNPC modNPC15 = npc.ModNPC;
			if (!(((modNPC15 != null) ? ((ModType)modNPC15).Name : null) == "Leviathan"))
			{
				ModNPC modNPC16 = npc.ModNPC;
				if (((modNPC16 != null) ? ((ModType)modNPC16).Name : null) == "CalamitasClone")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_005f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0064: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule9 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule9.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 1;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<FireHazard>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC17 = npc.ModNPC;
				if (((modNPC17 != null) ? ((ModType)modNPC17).Name : null) == "PlaguebringerGoliath")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_007d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						//IL_0095: Unknown result type (might be due to invalid IL or missing references)
						//IL_009a: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule10 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule10.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 3;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 3] = WeightedItemStack.op_Implicit(ModContent.ItemType<SARS>());
									val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<OmnicidesLaw>());
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<FlightoftheGoliath>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC18 = npc.ModNPC;
				if (((modNPC18 != null) ? ((ModType)modNPC18).Name : null) == "RavagerBody")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_005f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0064: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule11 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule11.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 1;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<SoulSplicer>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC19 = npc.ModNPC;
				if (((modNPC19 != null) ? ((ModType)modNPC19).Name : null) == "BereftVassal")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_007d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule12 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule12.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 2;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<DustDevilDrums>());
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<DesertedDrugDeal>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC20 = npc.ModNPC;
				if (((modNPC20 != null) ? ((ModType)modNPC20).Name : null) == "Providence")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_005f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0064: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule13 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule13.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 1;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<Transfiguration>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC21 = npc.ModNPC;
				if (((modNPC21 != null) ? ((ModType)modNPC21).Name : null) == "Polterghast")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_007d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						//IL_0095: Unknown result type (might be due to invalid IL or missing references)
						//IL_009a: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule14 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule14.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 3;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 3] = WeightedItemStack.op_Implicit(ModContent.ItemType<DeathAdder>());
									val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<FeralKeytar>());
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<PurgatoriumPandemonium>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC22 = npc.ModNPC;
				if (((modNPC22 != null) ? ((ModType)modNPC22).Name : null) == "OldDuke")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_007d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule15 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule15.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 2;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<IrradiatedKusarigama>());
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<OldDukesWisdom>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC23 = npc.ModNPC;
				if (((modNPC23 != null) ? ((ModType)modNPC23).Name : null) == "DevourerofGodsHead")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_007d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule16 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule16.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 2;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<MilkyWay>());
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<SavingGrace>());
									return false;
								}
							}
						}
						return false;
					}, false);
					return;
				}
				ModNPC modNPC24 = npc.ModNPC;
				if (((modNPC24 != null) ? ((ModType)modNPC24).Name : null) == "Yharon")
				{
					((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_007d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						if (val != null && val.condition is NotExpert)
						{
							foreach (IItemDropRuleChainAttempt chainedRule17 in val.ChainedRules)
							{
								IItemDropRule ruleToChain = chainedRule17.RuleToChain;
								AllOptionsAtOnceWithPityDropRule val2 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain is AllOptionsAtOnceWithPityDropRule) ? ruleToChain : null);
								if (val2 != null)
								{
									int num = val2.stacks.Length + 2;
									Array.Resize(ref val2.stacks, num);
									val2.stacks[num - 2] = WeightedItemStack.op_Implicit(ModContent.ItemType<PhoenicianBeak>());
									val2.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<DoomsdayCatharsis>());
									return false;
								}
							}
						}
						return false;
					}, false);
				}
				else
				{
					ModNPC modNPC25 = npc.ModNPC;
					if (((modNPC25 != null) ? ((ModType)modNPC25).Name : null) == "Goozma")
					{
						LeadingConditionRule normalOnly = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
						Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.Common(ModContent.ItemType<HarmonyoftheOldGod>(), 4, 1, 1), false);
						Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.Common(ModContent.ItemType<TimesOldRoman>(), 4, 1, 1), false);
						((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)normalOnly);
					}
				}
				return;
			}
		}
		((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
			if (val != null)
			{
				foreach (IItemDropRuleChainAttempt chainedRule18 in val.ChainedRules)
				{
					IItemDropRule ruleToChain = chainedRule18.RuleToChain;
					LeadingConditionRule val2 = (LeadingConditionRule)(object)((ruleToChain is LeadingConditionRule) ? ruleToChain : null);
					if (val2 != null && val2.condition is NotExpert)
					{
						foreach (IItemDropRuleChainAttempt chainedRule19 in val2.ChainedRules)
						{
							IItemDropRule ruleToChain2 = chainedRule19.RuleToChain;
							AllOptionsAtOnceWithPityDropRule val3 = (AllOptionsAtOnceWithPityDropRule)(object)((ruleToChain2 is AllOptionsAtOnceWithPityDropRule) ? ruleToChain2 : null);
							if (val3 != null)
							{
								if (ModContent.GetInstance<BalanceConfig>().convertItems)
								{
									val3.stacks[2] = WeightedItemStack.op_Implicit(ModContent.ItemType<AnahitasArpeggio>());
								}
								int num = val3.stacks.Length + 1;
								Array.Resize(ref val3.stacks, num);
								val3.stacks[num - 1] = WeightedItemStack.op_Implicit(ModContent.ItemType<TidalForce>());
								return false;
							}
						}
					}
				}
			}
			return false;
		}, false);
	}
}
