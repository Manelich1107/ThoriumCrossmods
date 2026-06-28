using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules;
using ThoriumRework.Items;

namespace ThoriumRework.BossChanges;

public class BossStatScaling : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return !ModLoader.HasMod("CalamityMod");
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

	public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
	{
		npc.lifeMax += (int)((ModContent.GetInstance<CompatConfig>().healthScale - 1f) * (float)npc.lifeMax);
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref HurtModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage *= ModContent.GetInstance<CompatConfig>().damageScale;
	}

	public override void PostAI(NPC npc)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ModNPC modNPC = npc.ModNPC;
		if (modNPC == null || !((ModType)modNPC).Name.Contains("BoreanStrider"))
		{
			((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity * (ModContent.GetInstance<CompatConfig>().speedScale - 1f);
		}
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected O, but got Unknown
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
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
}
