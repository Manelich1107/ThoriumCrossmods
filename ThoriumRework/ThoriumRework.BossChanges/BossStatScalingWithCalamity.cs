using System;
using System.Collections.Generic;
using CalamityMod;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules;
using ThoriumRework.Items;

namespace ThoriumRework.BossChanges;

[ExtendsFromMod(new string[] { "CalamityMod" })]
[JITWhenModsEnabled(new string[] { "CalamityMod" })]
public class BossStatScalingWithCalamity : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityMod");
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!npc.boss)
		{
			ModNPC modNPC = npc.ModNPC;
			if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) == "DistractingJellyfish"))
			{
				ModNPC modNPC2 = npc.ModNPC;
				if (!(((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "SpittingJellyfish"))
				{
					ModNPC modNPC3 = npc.ModNPC;
					if (!(((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "ZealousJellyfish"))
					{
						ModNPC modNPC4 = npc.ModNPC;
						if (!(((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "PyroCore"))
						{
							ModNPC modNPC5 = npc.ModNPC;
							if (!(((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "CryoCore"))
							{
								ModNPC modNPC6 = npc.ModNPC;
								if (!(((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "BioCore"))
								{
									ModNPC modNPC7 = npc.ModNPC;
									if (!(((modNPC7 != null) ? ((ModType)modNPC7).Name : null) == "EncroachingEnergy"))
									{
										ModNPC modNPC8 = npc.ModNPC;
										if (!(((modNPC8 != null) ? ((ModType)modNPC8).Name : null) == "CoalescedEnergy"))
										{
											ModNPC modNPC9 = npc.ModNPC;
											if (!(((modNPC9 != null) ? ((ModType)modNPC9).Name : null) == "PhylacteryofaThousandSouls"))
											{
												ModNPC modNPC10 = npc.ModNPC;
												if (!(((modNPC10 != null) ? ((ModType)modNPC10).Name : null) == "BiteyBaby"))
												{
													ModNPC modNPC11 = npc.ModNPC;
													if (!(((modNPC11 != null) ? ((ModType)modNPC11).Name : null) == "StormHatchling"))
													{
														ModNPC modNPC12 = npc.ModNPC;
														if (!(((modNPC12 != null) ? ((ModType)modNPC12).Name : null) == "FallenChampion"))
														{
															ModNPC modNPC13 = npc.ModNPC;
															if (!(((modNPC13 != null) ? ((ModType)modNPC13).Name : null) == "FallenChampion2"))
															{
																return false;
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
		ModNPC modNPC14 = npc.ModNPC;
		return ((modNPC14 != null) ? ((ModType)modNPC14).Mod.Name : null) == "ThoriumMod";
	}

	public override void ModifyTypeName(NPC npc, ref string typeName)
	{
		if (ModContent.GetInstance<ReworkConfig>().bossRenames)
		{
			string rename = "Mods.ThoriumRework.NPCRenames." + ((ModType)npc.ModNPC).Name;
			rename = Language.GetTextValue(rename);
			if (!string.IsNullOrWhiteSpace(rename) && !rename.Contains("Mods.ThoriumRework.NPCRenames."))
			{
				typeName = rename;
			}
		}
	}

	public override void SetDefaults(NPC npc)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			calamity.Call(new object[3] { "SetDefenseDamageNPC", npc, true });
		}
		ModNPC modNPC = npc.ModNPC;
		if (modNPC == null || !((ModType)modNPC).Name.Contains("TheGrandThunderBird"))
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (modNPC2 == null || !((ModType)modNPC2).Name.Contains("StormHatchling"))
			{
				ModNPC modNPC3 = npc.ModNPC;
				if (modNPC3 == null || !((ModType)modNPC3).Name.Contains("QueenJellyfish"))
				{
					ModNPC modNPC4 = npc.ModNPC;
					if (modNPC4 == null || !((ModType)modNPC4).Name.EndsWith("Jellyfish"))
					{
						ModNPC modNPC5 = npc.ModNPC;
						if (modNPC5 == null || !((ModType)modNPC5).Name.Contains("Viscount"))
						{
							ModNPC modNPC6 = npc.ModNPC;
							if (modNPC6 == null || !((ModType)modNPC6).Name.Contains("BiteyBaby"))
							{
								ModNPC modNPC7 = npc.ModNPC;
								if (modNPC7 == null || !((ModType)modNPC7).Name.Contains("StarScouter"))
								{
									ModNPC modNPC8 = npc.ModNPC;
									if (modNPC8 == null || !((ModType)modNPC8).Name.EndsWith("Core"))
									{
										ModNPC modNPC9 = npc.ModNPC;
										if (modNPC9 != null && ((ModType)modNPC9).Name.Contains("BuriedChampion"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = false;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
											return;
										}
										ModNPC modNPC10 = npc.ModNPC;
										if (modNPC10 != null && ((ModType)modNPC10).Name.Contains("GraniteEnergyStorm"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = true;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = false;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
											return;
										}
										ModNPC modNPC11 = npc.ModNPC;
										if (modNPC11 != null && ((ModType)modNPC11).Name.Contains("FallenBeholder"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = true;
											CalamityUtils.Calamity(npc).VulnerableToCold = true;
											return;
										}
										ModNPC modNPC12 = npc.ModNPC;
										if (modNPC12 != null && ((ModType)modNPC12).Name.Contains("BoreanStrider"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = true;
											CalamityUtils.Calamity(npc).VulnerableToWater = false;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = true;
											return;
										}
										ModNPC modNPC13 = npc.ModNPC;
										if (modNPC13 != null && ((ModType)modNPC13).Name.Contains("Lich"))
										{
											CalamityUtils.Calamity(npc).VulnerableToSickness = false;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
											return;
										}
										ModNPC modNPC14 = npc.ModNPC;
										if (modNPC14 != null && ((ModType)modNPC14).Name.Contains("ForgottenOne"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = false;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = true;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
											return;
										}
										ModNPC modNPC15 = npc.ModNPC;
										if (modNPC15 != null && ((ModType)modNPC15).Name.Contains("Aquaius"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = false;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = true;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
											return;
										}
										ModNPC modNPC16 = npc.ModNPC;
										if (modNPC16 != null && ((ModType)modNPC16).Name.Contains("Omnicide"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = false;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = false;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
											return;
										}
										ModNPC modNPC17 = npc.ModNPC;
										if (modNPC17 != null && ((ModType)modNPC17).Name.Contains("SlagFury"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = true;
											CalamityUtils.Calamity(npc).VulnerableToCold = true;
											CalamityUtils.Calamity(npc).VulnerableToSickness = false;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
											return;
										}
										ModNPC modNPC18 = npc.ModNPC;
										if (modNPC18 != null && ((ModType)modNPC18).Name.Contains("DreamEater"))
										{
											CalamityUtils.Calamity(npc).VulnerableToHeat = false;
											CalamityUtils.Calamity(npc).VulnerableToWater = false;
											CalamityUtils.Calamity(npc).VulnerableToCold = false;
											CalamityUtils.Calamity(npc).VulnerableToSickness = false;
											CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
										}
										return;
									}
								}
								CalamityUtils.Calamity(npc).VulnerableToHeat = false;
								CalamityUtils.Calamity(npc).VulnerableToWater = true;
								CalamityUtils.Calamity(npc).VulnerableToCold = false;
								CalamityUtils.Calamity(npc).VulnerableToSickness = false;
								CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
								return;
							}
						}
						CalamityUtils.Calamity(npc).VulnerableToHeat = true;
						CalamityUtils.Calamity(npc).VulnerableToSickness = true;
						return;
					}
				}
				CalamityUtils.Calamity(npc).VulnerableToHeat = false;
				CalamityUtils.Calamity(npc).VulnerableToWater = false;
				CalamityUtils.Calamity(npc).VulnerableToCold = true;
				CalamityUtils.Calamity(npc).VulnerableToSickness = true;
				CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
				return;
			}
		}
		CalamityUtils.Calamity(npc).VulnerableToHeat = false;
		CalamityUtils.Calamity(npc).VulnerableToCold = true;
		CalamityUtils.Calamity(npc).VulnerableToSickness = true;
		CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
	}

	public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
	{
		Mod Calamity = default(Mod);
		bool b = default(bool);
		int num;
		if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
		{
			object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
			if (obj is bool)
			{
				b = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			ModNPC modNPC = npc.ModNPC;
			if (modNPC != null && ((ModType)modNPC).Name.Contains("TheGrandThunderBird"))
			{
				npc.lifeMax *= 125;
			}
			else
			{
				ModNPC modNPC2 = npc.ModNPC;
				if (modNPC2 != null && ((ModType)modNPC2).Name.Contains("QueenJellyfish"))
				{
					npc.lifeMax *= 115;
				}
				else
				{
					ModNPC modNPC3 = npc.ModNPC;
					if (modNPC3 != null && ((ModType)modNPC3).Name.EndsWith("Jellyfish"))
					{
						npc.lifeMax *= 135;
					}
					else
					{
						ModNPC modNPC4 = npc.ModNPC;
						if (modNPC4 != null && ((ModType)modNPC4).Name.Contains("Viscount"))
						{
							npc.lifeMax *= 110;
						}
						else
						{
							ModNPC modNPC5 = npc.ModNPC;
							if (modNPC5 != null && ((ModType)modNPC5).Name.Contains("BiteyBaby"))
							{
								npc.lifeMax *= 120;
							}
							else
							{
								ModNPC modNPC6 = npc.ModNPC;
								if (modNPC6 != null && ((ModType)modNPC6).Name.Contains("StarScouter"))
								{
									npc.lifeMax *= 105;
								}
								else
								{
									ModNPC modNPC7 = npc.ModNPC;
									if (modNPC7 != null && ((ModType)modNPC7).Name.EndsWith("Core"))
									{
										npc.lifeMax *= 125;
									}
									else
									{
										ModNPC modNPC8 = npc.ModNPC;
										if (modNPC8 != null && ((ModType)modNPC8).Name.Contains("BuriedChampion"))
										{
											npc.lifeMax *= 75;
										}
										else
										{
											ModNPC modNPC9 = npc.ModNPC;
											if (modNPC9 != null && ((ModType)modNPC9).Name.Contains("GraniteEnergyStorm"))
											{
												npc.lifeMax *= 75;
											}
											else
											{
												ModNPC modNPC10 = npc.ModNPC;
												if (modNPC10 != null && ((ModType)modNPC10).Name.EndsWith("Energy"))
												{
													npc.lifeMax *= 80;
												}
												else
												{
													ModNPC modNPC11 = npc.ModNPC;
													if (modNPC11 != null && ((ModType)modNPC11).Name.Contains("FallenBeholder"))
													{
														npc.lifeMax *= 65;
													}
													else
													{
														ModNPC modNPC12 = npc.ModNPC;
														if (modNPC12 != null && ((ModType)modNPC12).Name.Contains("Lich"))
														{
															npc.lifeMax *= 30;
														}
														else
														{
															ModNPC modNPC13 = npc.ModNPC;
															if (modNPC13 != null && ((ModType)modNPC13).Name.Contains("Phylactery"))
															{
																npc.lifeMax *= 35;
															}
															else
															{
																ModNPC modNPC14 = npc.ModNPC;
																if (modNPC14 != null && ((ModType)modNPC14).Name.Contains("ForgottenOne"))
																{
																	npc.lifeMax *= 15;
																}
																else
																{
																	ModNPC modNPC15 = npc.ModNPC;
																	if (modNPC15 != null && ((ModType)modNPC15).Name.Contains("SlagFury"))
																	{
																		npc.lifeMax *= 2;
																	}
																	else
																	{
																		ModNPC modNPC16 = npc.ModNPC;
																		if (modNPC16 != null && ((ModType)modNPC16).Name.Contains("Aquaius"))
																		{
																			npc.lifeMax *= 2;
																		}
																		else
																		{
																			ModNPC modNPC17 = npc.ModNPC;
																			if (modNPC17 != null && ((ModType)modNPC17).Name.Contains("Omnicide"))
																			{
																				npc.lifeMax *= 2;
																			}
																			else
																			{
																				ModNPC modNPC18 = npc.ModNPC;
																				if (modNPC18 != null && ((ModType)modNPC18).Name.Contains("DreamEater"))
																				{
																					npc.lifeMax *= 2;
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
			if (ModLoader.HasMod("FargowiltasCrossmod"))
			{
				if (npc.lifeMax >= 100000000)
				{
					npc.lifeMax /= 100;
				}
				else if (npc.lifeMax >= 10000000)
				{
					npc.lifeMax /= 10;
				}
			}
		}
		npc.lifeMax += (int)((ModContent.GetInstance<CompatConfig>().healthScale - 1f) * (float)npc.lifeMax);
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "Lich" && ModContent.GetInstance<CompatConfig>().extraItems)
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				LeadingConditionRule val = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
				if (val != null && val.condition is NotExpert)
				{
					foreach (IItemDropRuleChainAttempt chainedRule in val.ChainedRules)
					{
						IItemDropRule ruleToChain = chainedRule.RuleToChain;
						MultipleFromRulesRule val2 = (MultipleFromRulesRule)(object)((ruleToChain is MultipleFromRulesRule) ? ruleToChain : null);
						if (val2 != null)
						{
							int num = val2.options.Length + 1;
							Array.Resize(ref val2.options, num);
							val2.options[num - 1] = ItemDropRule.Common(ModContent.ItemType<SoulSnatcher>(), 1, 1, 1);
							return false;
						}
					}
				}
				return false;
			}, false);
		}
		int type = -1;
		ModNPC modNPC2 = npc.ModNPC;
		if (modNPC2 != null && ((ModType)modNPC2).Name.Contains("TheGrandThunderBird"))
		{
			ModItem m = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("ZephyrWingsCosmetic", ref m))
			{
				type = m.Type;
			}
		}
		else
		{
			ModNPC modNPC3 = npc.ModNPC;
			if (modNPC3 != null && ((ModType)modNPC3).Name.Contains("QueenJellyfish"))
			{
				ModItem m2 = default(ModItem);
				if (((ModType)this).Mod.TryFind<ModItem>("QueenJellyPinCosmetic", ref m2))
				{
					type = m2.Type;
				}
			}
			else
			{
				ModNPC modNPC4 = npc.ModNPC;
				if (modNPC4 != null && ((ModType)modNPC4).Name.Contains("Viscount"))
				{
					ModItem m3 = default(ModItem);
					if (((ModType)this).Mod.TryFind<ModItem>("VampireCapeCosmetic", ref m3))
					{
						type = m3.Type;
					}
				}
				else
				{
					ModNPC modNPC5 = npc.ModNPC;
					if (modNPC5 != null && ((ModType)modNPC5).Name.Contains("StarScouter"))
					{
						ModItem m4 = default(ModItem);
						if (((ModType)this).Mod.TryFind<ModItem>("StarScoutReticleCosmetic", ref m4))
						{
							type = m4.Type;
						}
					}
					else
					{
						ModNPC modNPC6 = npc.ModNPC;
						if (modNPC6 != null && ((ModType)modNPC6).Name.Contains("BuriedChampion"))
						{
							ModItem m5 = default(ModItem);
							if (((ModType)this).Mod.TryFind<ModItem>("BannerofWarCosmetic", ref m5))
							{
								type = m5.Type;
							}
						}
						else
						{
							ModNPC modNPC7 = npc.ModNPC;
							if (modNPC7 != null && ((ModType)modNPC7).Name.Contains("GraniteEnergyStorm"))
							{
								ModItem m6 = default(ModItem);
								if (((ModType)this).Mod.TryFind<ModItem>("BandofCratonsCosmetic", ref m6))
								{
									type = m6.Type;
								}
							}
							else
							{
								ModNPC modNPC8 = npc.ModNPC;
								if (modNPC8 != null && ((ModType)modNPC8).Name.Contains("FallenBeholder"))
								{
									ModItem m7 = default(ModItem);
									if (((ModType)this).Mod.TryFind<ModItem>("BeholderTentaclesCosmetic", ref m7))
									{
										type = m7.Type;
									}
								}
								else
								{
									ModNPC modNPC9 = npc.ModNPC;
									if (modNPC9 != null && ((ModType)modNPC9).Name.Contains("BoreanStrider"))
									{
										ModItem m8 = default(ModItem);
										if (((ModType)this).Mod.TryFind<ModItem>("StriderMouthguardCosmetic", ref m8))
										{
											type = m8.Type;
										}
									}
									else
									{
										ModNPC modNPC10 = npc.ModNPC;
										if (modNPC10 != null && ((ModType)modNPC10).Name.Contains("Lich"))
										{
											ModItem m9 = default(ModItem);
											if (((ModType)this).Mod.TryFind<ModItem>("UndyingGazeCosmetic", ref m9))
											{
												type = m9.Type;
											}
										}
										else
										{
											ModNPC modNPC11 = npc.ModNPC;
											ModItem m10 = default(ModItem);
											if (modNPC11 != null && ((ModType)modNPC11).Name.Contains("ForgottenOne") && ((ModType)this).Mod.TryFind<ModItem>("DeepDarkShellShieldCosmetic", ref m10))
											{
												type = m10.Type;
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
		if (type > 0 && (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly) && ModContent.GetInstance<CompatConfig>().extraItems)
		{
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(type, 10, 1, 1), (IItemDropRule)new DropNothing()));
		}
		if (ModLoader.HasMod("FargowiltasCrossmod"))
		{
			return;
		}
		List<(int, int, int, int)> dropCache = new List<(int, int, int, int)>();
		((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
		{
			ItemDropWithConditionRule val = (ItemDropWithConditionRule)(object)((rule is ItemDropWithConditionRule) ? rule : null);
			if (val != null && val.condition is IsMasterMode)
			{
				dropCache.Add((((CommonDrop)val).itemId, ((CommonDrop)val).chanceDenominator, ((CommonDrop)val).amountDroppedMinimum, ((CommonDrop)val).amountDroppedMaximum));
				return true;
			}
			return false;
		}, true);
		foreach (var i in dropCache)
		{
			DropHelper.Add(DropHelper.DefineConditionalDropSet((ILoot)(object)npcLoot, DropHelper.RevAndMaster), i.Item1, i.Item2, i.Item3, i.Item4, false);
		}
		dropCache.Clear();
	}

	public override void PostAI(NPC npc)
	{
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		Mod Calamity = default(Mod);
		bool b = default(bool);
		int num;
		if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
		{
			object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
			if (obj is bool)
			{
				b = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			ModNPC modNPC = npc.ModNPC;
			if (modNPC != null && ((ModType)modNPC).Name.Contains("BoreanStrider"))
			{
				return;
			}
			ModNPC modNPC2 = npc.ModNPC;
			if (modNPC2 != null && ((ModType)modNPC2).Name.Contains("ForgottenOne"))
			{
				GlobalNPC abyssion = (GlobalNPC)(object)npc.GetGlobalNPC<AbyssionRework>();
				if (abyssion != null)
				{
					((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
					abyssion.PreAI(npc);
					abyssion.AI(npc);
					abyssion.PostAI(npc);
					goto IL_0439;
				}
			}
			ModNPC modNPC3 = npc.ModNPC;
			if (!(((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "StarScouter"))
			{
				ModNPC modNPC4 = npc.ModNPC;
				if (!(((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "PyroCore"))
				{
					ModNPC modNPC5 = npc.ModNPC;
					if (!(((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "CryoCore"))
					{
						ModNPC modNPC6 = npc.ModNPC;
						if (!(((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "BioCore"))
						{
							goto IL_017b;
						}
					}
				}
			}
			GlobalNPC scout = (GlobalNPC)(object)npc.GetGlobalNPC<StarScouterRework>();
			if (scout == null)
			{
				goto IL_017b;
			}
			((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
			if (scout.PreAI(npc))
			{
				scout.AI(npc);
			}
			scout.PostAI(npc);
		}
		goto IL_0439;
		IL_0235:
		ModNPC modNPC7 = npc.ModNPC;
		if (!(((modNPC7 != null) ? ((ModType)modNPC7).Name : null) == "Viscount"))
		{
			ModNPC modNPC8 = npc.ModNPC;
			if (!(((modNPC8 != null) ? ((ModType)modNPC8).Name : null) == "BiteyBaby"))
			{
				goto IL_02b3;
			}
		}
		GlobalNPC v = (GlobalNPC)(object)npc.GetGlobalNPC<ViscountRework>();
		if (v == null)
		{
			goto IL_02b3;
		}
		((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
		if (v.PreAI(npc))
		{
			v.AI(npc);
		}
		v.PostAI(npc);
		goto IL_0439;
		IL_017b:
		ModNPC modNPC9 = npc.ModNPC;
		if (!(((modNPC9 != null) ? ((ModType)modNPC9).Name : null) == "QueenJellyfish"))
		{
			ModNPC modNPC10 = npc.ModNPC;
			if (!(((modNPC10 != null) ? ((ModType)modNPC10).Name : null) == "DistractingJellyfish"))
			{
				ModNPC modNPC11 = npc.ModNPC;
				if (!(((modNPC11 != null) ? ((ModType)modNPC11).Name : null) == "SpittingJellyfish"))
				{
					ModNPC modNPC12 = npc.ModNPC;
					if (!(((modNPC12 != null) ? ((ModType)modNPC12).Name : null) == "ZealousJellyfish"))
					{
						goto IL_0235;
					}
				}
			}
		}
		GlobalNPC qj = (GlobalNPC)(object)npc.GetGlobalNPC<QueenJellyfishRework>();
		if (qj == null)
		{
			goto IL_0235;
		}
		((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
		if (qj.PreAI(npc))
		{
			qj.AI(npc);
		}
		qj.PostAI(npc);
		goto IL_0439;
		IL_02b3:
		ModNPC modNPC13 = npc.ModNPC;
		if (modNPC13 != null && ((ModType)modNPC13).Name.Contains("Energy"))
		{
			GlobalNPC ges = (GlobalNPC)(object)npc.GetGlobalNPC<GraniteEnergyStormRework>();
			if (ges != null)
			{
				((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
				if (ges.PreAI(npc))
				{
					ges.AI(npc);
				}
				ges.PostAI(npc);
				goto IL_0439;
			}
		}
		ModNPC modNPC14 = npc.ModNPC;
		if (((modNPC14 != null) ? ((ModType)modNPC14).Name : null) == "StormHatchling")
		{
			((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
			ModNPC modNPC15 = npc.ModNPC;
			if (modNPC15 != null)
			{
				modNPC15.AI();
			}
		}
		else
		{
			ModNPC modNPC16 = npc.ModNPC;
			if (modNPC16 == null || !((ModType)modNPC16).Name.Contains("Lich"))
			{
				ModNPC modNPC17 = npc.ModNPC;
				if (modNPC17 == null || !((ModType)modNPC17).Name.Contains("SlagFury"))
				{
					ModNPC modNPC18 = npc.ModNPC;
					if (modNPC18 == null || !((ModType)modNPC18).Name.Contains("Aquaius"))
					{
						ModNPC modNPC19 = npc.ModNPC;
						if (modNPC19 == null || !((ModType)modNPC19).Name.Contains("Omnicide"))
						{
							ModNPC modNPC20 = npc.ModNPC;
							if (modNPC20 == null || !((ModType)modNPC20).Name.Contains("DreamEater"))
							{
								GlobalNPC g = (GlobalNPC)(object)npc.GetGlobalNPC<BossOverrides>();
								if (g != null)
								{
									((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity;
									g.PreAI(npc);
									g.AI(npc);
									g.PostAI(npc);
								}
							}
						}
					}
				}
			}
		}
		goto IL_0439;
		IL_0439:
		((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity * (ModContent.GetInstance<CompatConfig>().speedScale - 1f);
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref HurtModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage *= ModContent.GetInstance<CompatConfig>().damageScale;
	}
}
