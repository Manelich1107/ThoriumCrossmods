using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.Enums;
using CalamityMod.NPCs;
using CalamityMod.Particles;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.NPCs.BossFallenBeholder;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossThePrimordials;
using ThoriumMod.Sounds;

namespace CalamityBardHealer;

public class NPCChanges : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (!ModLoader.HasMod("ThoriumRework") && !ModLoader.HasMod("RagnarokMod"))
		{
			if (!npc.boss && !(npc.ModNPC is ScouterCoreBase) && !(npc.ModNPC is CoalescedEnergy) && !(npc.ModNPC is EncroachingEnergy) && !(npc.ModNPC is EnergyConduit))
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
							if ((modNPC4 == null || !((ModType)modNPC4).Name.StartsWith("FallenChampion")) && !(npc.ModNPC is StormHatchling))
							{
								ModNPC modNPC5 = npc.ModNPC;
								if (!(((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "EncroachingEnergy"))
								{
									ModNPC modNPC6 = npc.ModNPC;
									if (!(((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "BiteyBaby") && !(npc.ModNPC is Beholder))
									{
										goto IL_015f;
									}
								}
							}
						}
					}
				}
			}
			ModNPC modNPC7 = npc.ModNPC;
			return ((modNPC7 != null) ? ((ModType)modNPC7).Mod.Name : null) == "ThoriumMod";
		}
		goto IL_015f;
		IL_015f:
		return false;
	}

	public override void SetDefaults(NPC npc)
	{
		Mod calamity = default(Mod);
		if (ModContent.GetInstance<BalanceConfig>().defenseDamage && ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			calamity.Call(new object[3] { "SetDefenseDamageNPC", npc, true });
		}
		if (npc.ModNPC is TheGrandThunderBird || npc.ModNPC is StormHatchling)
		{
			CalamityUtils.Calamity(npc).VulnerableToHeat = false;
			CalamityUtils.Calamity(npc).VulnerableToCold = true;
			CalamityUtils.Calamity(npc).VulnerableToSickness = true;
			CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		if (modNPC == null || !((ModType)modNPC).Name.Contains("QueenJellyfish"))
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (modNPC2 == null || !((ModType)modNPC2).Name.EndsWith("Jellyfish"))
			{
				ModNPC modNPC3 = npc.ModNPC;
				if (modNPC3 == null || !((ModType)modNPC3).Name.Contains("Viscount"))
				{
					ModNPC modNPC4 = npc.ModNPC;
					if (modNPC4 == null || !((ModType)modNPC4).Name.Contains("BiteyBaby"))
					{
						if (npc.ModNPC is StarScouter || npc.ModNPC is ScouterCoreBase)
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = true;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = false;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
							return;
						}
						if (npc.ModNPC is BuriedChampion)
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = false;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
							return;
						}
						if (npc.ModNPC is GraniteEnergyStorm || npc.ModNPC is CoalescedEnergy || npc.ModNPC is EncroachingEnergy || npc.ModNPC is EnergyConduit)
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = true;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = false;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
							return;
						}
						ModNPC modNPC5 = npc.ModNPC;
						if (modNPC5 != null && ((ModType)modNPC5).Name.Contains("FallenBeholder"))
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = true;
							CalamityUtils.Calamity(npc).VulnerableToCold = true;
							return;
						}
						ModNPC modNPC6 = npc.ModNPC;
						if (modNPC6 != null && ((ModType)modNPC6).Name.Contains("BoreanStrider"))
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = true;
							CalamityUtils.Calamity(npc).VulnerableToWater = false;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = true;
							return;
						}
						ModNPC modNPC7 = npc.ModNPC;
						if (modNPC7 != null && ((ModType)modNPC7).Name.Contains("Lich"))
						{
							CalamityUtils.Calamity(npc).VulnerableToSickness = false;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
							return;
						}
						ModNPC modNPC8 = npc.ModNPC;
						if (modNPC8 != null && ((ModType)modNPC8).Name.Contains("ForgottenOne"))
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = false;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = true;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
						}
						else if (npc.ModNPC is Aquaius)
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = false;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = true;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
						}
						else if (npc.ModNPC is Omnicide)
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = false;
							CalamityUtils.Calamity(npc).VulnerableToCold = false;
							CalamityUtils.Calamity(npc).VulnerableToSickness = false;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
						}
						else if (npc.ModNPC is SlagFury)
						{
							CalamityUtils.Calamity(npc).VulnerableToHeat = false;
							CalamityUtils.Calamity(npc).VulnerableToWater = true;
							CalamityUtils.Calamity(npc).VulnerableToCold = true;
							CalamityUtils.Calamity(npc).VulnerableToSickness = false;
							CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
						}
						else if (npc.ModNPC is DreamEater)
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
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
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

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (npc.ModNPC is FallenBeholder && CalamityWorld.revenge)
		{
			npc.ai[0] = (npc.ai[1] = (npc.ai[2] = (npc.ai[3] = -60f)));
		}
	}

	private static bool UpdateCustomAIs(NPC npc, ref float[] ai, bool death, Mod thorium)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1681: Unknown result type (might be due to invalid IL or missing references)
		//IL_1692: Unknown result type (might be due to invalid IL or missing references)
		//IL_169c: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected O, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2663: Unknown result type (might be due to invalid IL or missing references)
		//IL_2674: Unknown result type (might be due to invalid IL or missing references)
		//IL_182f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1832: Unknown result type (might be due to invalid IL or missing references)
		//IL_1837: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1806: Unknown result type (might be due to invalid IL or missing references)
		//IL_180b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1783: Unknown result type (might be due to invalid IL or missing references)
		//IL_1788: Unknown result type (might be due to invalid IL or missing references)
		//IL_178b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1790: Unknown result type (might be due to invalid IL or missing references)
		//IL_1795: Unknown result type (might be due to invalid IL or missing references)
		//IL_179a: Unknown result type (might be due to invalid IL or missing references)
		//IL_179f: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_34dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_268e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2693: Unknown result type (might be due to invalid IL or missing references)
		//IL_2699: Unknown result type (might be due to invalid IL or missing references)
		//IL_269e: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1878: Unknown result type (might be due to invalid IL or missing references)
		//IL_1882: Unknown result type (might be due to invalid IL or missing references)
		//IL_1887: Unknown result type (might be due to invalid IL or missing references)
		//IL_1890: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1972: Unknown result type (might be due to invalid IL or missing references)
		//IL_1990: Unknown result type (might be due to invalid IL or missing references)
		//IL_1995: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_358c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3591: Unknown result type (might be due to invalid IL or missing references)
		//IL_35a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3522: Unknown result type (might be due to invalid IL or missing references)
		//IL_3527: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c83: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3535: Unknown result type (might be due to invalid IL or missing references)
		//IL_3299: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3257: Unknown result type (might be due to invalid IL or missing references)
		//IL_325c: Unknown result type (might be due to invalid IL or missing references)
		//IL_325f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3264: Unknown result type (might be due to invalid IL or missing references)
		//IL_3266: Unknown result type (might be due to invalid IL or missing references)
		//IL_326b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3272: Unknown result type (might be due to invalid IL or missing references)
		//IL_327e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3282: Unknown result type (might be due to invalid IL or missing references)
		//IL_3297: Expected O, but got Unknown
		//IL_33c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_33cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_3402: Expected O, but got Unknown
		//IL_3404: Unknown result type (might be due to invalid IL or missing references)
		//IL_340e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3413: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f34: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f60: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f79: Expected O, but got Unknown
		//IL_2f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f80: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3000: Unknown result type (might be due to invalid IL or missing references)
		//IL_3004: Unknown result type (might be due to invalid IL or missing references)
		//IL_3019: Expected O, but got Unknown
		//IL_301a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3032: Unknown result type (might be due to invalid IL or missing references)
		//IL_303c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3041: Unknown result type (might be due to invalid IL or missing references)
		//IL_3047: Unknown result type (might be due to invalid IL or missing references)
		//IL_304c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3052: Unknown result type (might be due to invalid IL or missing references)
		//IL_305c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3068: Unknown result type (might be due to invalid IL or missing references)
		//IL_306c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3081: Expected O, but got Unknown
		//IL_23db: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_238b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2390: Unknown result type (might be due to invalid IL or missing references)
		//IL_2393: Unknown result type (might be due to invalid IL or missing references)
		//IL_2398: Unknown result type (might be due to invalid IL or missing references)
		//IL_239a: Unknown result type (might be due to invalid IL or missing references)
		//IL_239f: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_23bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d9: Expected O, but got Unknown
		//IL_19c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19df: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1609: Unknown result type (might be due to invalid IL or missing references)
		//IL_160e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3549: Unknown result type (might be due to invalid IL or missing references)
		//IL_354e: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3304: Unknown result type (might be due to invalid IL or missing references)
		//IL_330e: Unknown result type (might be due to invalid IL or missing references)
		//IL_334c: Unknown result type (might be due to invalid IL or missing references)
		//IL_336f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3379: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2800: Unknown result type (might be due to invalid IL or missing references)
		//IL_2803: Unknown result type (might be due to invalid IL or missing references)
		//IL_2808: Unknown result type (might be due to invalid IL or missing references)
		//IL_280a: Unknown result type (might be due to invalid IL or missing references)
		//IL_280f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2816: Unknown result type (might be due to invalid IL or missing references)
		//IL_2831: Unknown result type (might be due to invalid IL or missing references)
		//IL_2838: Unknown result type (might be due to invalid IL or missing references)
		//IL_284d: Expected O, but got Unknown
		//IL_20ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2107: Unknown result type (might be due to invalid IL or missing references)
		//IL_210d: Unknown result type (might be due to invalid IL or missing references)
		//IL_210f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2119: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2713: Unknown result type (might be due to invalid IL or missing references)
		//IL_2718: Unknown result type (might be due to invalid IL or missing references)
		//IL_2726: Unknown result type (might be due to invalid IL or missing references)
		//IL_272c: Unknown result type (might be due to invalid IL or missing references)
		//IL_272e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2738: Unknown result type (might be due to invalid IL or missing references)
		//IL_2763: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_250a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_105a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1108: Unknown result type (might be due to invalid IL or missing references)
		//IL_1113: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1210: Unknown result type (might be due to invalid IL or missing references)
		//IL_121b: Unknown result type (might be due to invalid IL or missing references)
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1275: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_131e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1329: Unknown result type (might be due to invalid IL or missing references)
		//IL_1378: Unknown result type (might be due to invalid IL or missing references)
		//IL_1383: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_142c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1437: Unknown result type (might be due to invalid IL or missing references)
		//IL_1486: Unknown result type (might be due to invalid IL or missing references)
		//IL_1491: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_153a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1545: Unknown result type (might be due to invalid IL or missing references)
		//IL_1594: Unknown result type (might be due to invalid IL or missing references)
		//IL_159f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3111: Unknown result type (might be due to invalid IL or missing references)
		//IL_3117: Unknown result type (might be due to invalid IL or missing references)
		//IL_3119: Unknown result type (might be due to invalid IL or missing references)
		//IL_311e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3123: Unknown result type (might be due to invalid IL or missing references)
		//IL_3125: Unknown result type (might be due to invalid IL or missing references)
		//IL_312a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3146: Unknown result type (might be due to invalid IL or missing references)
		//IL_314e: Unknown result type (might be due to invalid IL or missing references)
		//IL_315e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2480: Unknown result type (might be due to invalid IL or missing references)
		//IL_2485: Unknown result type (might be due to invalid IL or missing references)
		//IL_2499: Unknown result type (might be due to invalid IL or missing references)
		//IL_249f: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_29dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_29eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f71: Unknown result type (might be due to invalid IL or missing references)
		//IL_317c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3198: Unknown result type (might be due to invalid IL or missing references)
		//IL_319e: Unknown result type (might be due to invalid IL or missing references)
		//IL_31a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_31d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_31e2: Expected O, but got Unknown
		//IL_2b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2875: Unknown result type (might be due to invalid IL or missing references)
		//IL_287a: Unknown result type (might be due to invalid IL or missing references)
		//IL_288e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2894: Unknown result type (might be due to invalid IL or missing references)
		//IL_2896: Unknown result type (might be due to invalid IL or missing references)
		//IL_28a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2529: Unknown result type (might be due to invalid IL or missing references)
		//IL_252e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2542: Unknown result type (might be due to invalid IL or missing references)
		//IL_2548: Unknown result type (might be due to invalid IL or missing references)
		//IL_254a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2554: Unknown result type (might be due to invalid IL or missing references)
		//IL_2180: Unknown result type (might be due to invalid IL or missing references)
		//IL_2185: Unknown result type (might be due to invalid IL or missing references)
		//IL_2199: Unknown result type (might be due to invalid IL or missing references)
		//IL_219f: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2211: Unknown result type (might be due to invalid IL or missing references)
		//IL_2216: Unknown result type (might be due to invalid IL or missing references)
		//IL_222e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2238: Expected O, but got Unknown
		//IL_224b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2250: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22dc: Unknown result type (might be due to invalid IL or missing references)
		if (npc.ModNPC is StormHatchling && npc.target > -1)
		{
			if ((ai[0] += 1f) > 180f)
			{
				if (Main.netMode != 1)
				{
					Vector2 shootDir = Vector2.Normalize(((Entity)Main.player[npc.target]).Center - ((Entity)npc).Center) * 10f;
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, shootDir, thorium.Find<ModProjectile>("GrandThunderBirdZap").Type, 15, 0f, Main.myPlayer, 1f, 0f, 0f);
				}
				ai[0] = 0f;
			}
			return false;
		}
		ModNPC modNPC = npc.ModNPC;
		TheGrandThunderBird bird = (TheGrandThunderBird)(object)((modNPC is TheGrandThunderBird) ? modNPC : null);
		Vector2 val;
		if (bird != null && npc.target > -1)
		{
			Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
			if (npc.ai[3] == 1f)
			{
				if (npc.ai[2] > 90f && npc.ai[2] < 300f)
				{
					bird.chargeDecide = (byte)((targetPos.X < ((Entity)npc).Center.X) ? 1u : 2u);
				}
				if (npc.ai[2] > 120f && npc.ai[2] < 300f)
				{
					((ModNPC)bird).AI();
					float mult = (death ? 1.1f : 1.05f);
					val = targetPos + new Vector2((bird.chargeDecide == 1) ? (-400f) : 400f, 0f) - ((Entity)npc).Center;
					float dist = ((Vector2)(ref val)).LengthSquared();
					if (dist > 400f * mult)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * mult;
					}
					else if (dist <= 400f)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
					}
					return true;
				}
				if (npc.ai[2] == (death ? 345f : 360f))
				{
					if (ai[1] == 0f)
					{
						npc.ai[0] = 0f;
						npc.ai[2] = 120f;
						bird.chargeDecide = (byte)((targetPos.X < ((Entity)npc).Center.X) ? 1u : 2u);
						ai[1] = 1f;
						npc.netUpdate = true;
						return true;
					}
					npc.ai[2] = 390f;
					ai[1] = 2f;
				}
				else if (npc.ai[2] > 300f && npc.ai[2] < 390f)
				{
					((Entity)npc).velocity.X *= (death ? 1.1f : 1.05f);
				}
			}
			else if (ai[1] == 2f)
			{
				ai[1] = 0f;
				((Entity)npc).velocity.X *= 0.1f;
			}
		}
		if (npc.ModNPC is BuriedChampion && (double)npc.life < (double)npc.lifeMax * 0.66 && (double)npc.life > (double)npc.lifeMax * 0.33 && npc.target > -1)
		{
			Player player = Main.player[npc.target];
			if (npc.ai[2] == 599f && !player.dead && Main.netMode != 1)
			{
				Projectile.NewProjectile((IEntitySource)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player, (string)null), ((Entity)player).Center, Vector2.Zero, thorium.Find<ModProjectile>("BuriedDaggerSpawner").Type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		ModNPC modNPC2 = npc.ModNPC;
		StarScouter star = (StarScouter)(object)((modNPC2 is StarScouter) ? modNPC2 : null);
		if (star != null && Main.netMode != 1 && npc.target > -1)
		{
			Player player2 = Main.player[npc.target];
			if ((double)npc.life >= (double)npc.lifeMax * 0.6 && !player2.dead && npc.ai[0] == -1f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
			{
				Vector2 pos = default(Vector2);
				((Vector2)(ref pos))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f);
				Vector2 directionTowardsPlayer = ((Entity)player2).DirectionFrom(pos);
				for (int i = -1; i <= 1; i += 2)
				{
					IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
					Vector2 val2 = pos;
					double num = (float)i * ((float)Math.PI / 4f) * 0.6f;
					val = default(Vector2);
					Projectile.NewProjectile(source_FromAI, val2, Utils.RotatedBy(directionTowardsPlayer, num, val) * 9f, thorium.Find<ModProjectile>("VaporizeBlast").Type, 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.6 && star.tripleSpawn && !player2.dead && npc.ai[0] == 59f)
			{
				Vector2 directionTowardsPlayer2 = ((Entity)player2).DirectionFrom(((Entity)npc).Center);
				for (int j = -1; j <= 1; j += 2)
				{
					IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
					Vector2 center = ((Entity)npc).Center;
					double num2 = (float)j * ((float)Math.PI / 4f) * 0.6f;
					val = default(Vector2);
					Projectile.NewProjectile(source_FromAI2, center, Utils.RotatedBy(directionTowardsPlayer2, num2, val) * 9f, thorium.Find<ModProjectile>("VaporizeBlast").Type, 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		ModNPC modNPC3 = npc.ModNPC;
		GraniteEnergyStorm storm = (GraniteEnergyStorm)(object)((modNPC3 is GraniteEnergyStorm) ? modNPC3 : null);
		if (storm != null && npc.target > -1)
		{
			Player player3 = Main.player[npc.target];
			if (!player3.dead && (double)npc.life >= (double)npc.lifeMax * 0.75 && (npc.ai[1] += 1f) >= 180f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player3).position, ((Entity)player3).width, ((Entity)player3).height))
			{
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, ((Entity)player3).DirectionFrom(((Entity)npc).Center) * 12f, thorium.Find<ModProjectile>("GraniteCharge").Type, 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[1] = (float)storm.rage - 60f;
			}
		}
		if (npc.ModNPC is Beholder)
		{
			if (ai[0] > 0f)
			{
				Vector2 toBoss = ((Entity)Main.npc[(int)ai[0] - 1]).Center - ((Entity)npc).Center;
				Vector2 velocity = ((Entity)npc).velocity;
				Vector2 val3 = Utils.SafeNormalize(toBoss, Vector2.UnitY);
				double num3 = ai[2];
				val = default(Vector2);
				((Entity)npc).velocity = velocity + Utils.RotatedBy(val3, num3, val) * (float.IsNaN(((Vector2)(ref toBoss)).Length()) ? ai[1] : (((Vector2)(ref toBoss)).Length() - ai[1])) * 0.005f;
				((Entity)npc).velocity = ((Entity)npc).velocity * 0.9f;
			}
			else
			{
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC coznix = enumerator.Current;
					if (coznix.ModNPC is FallenBeholder)
					{
						ai[0] = ((Entity)coznix).whoAmI + 1;
						ai[1] = Main.rand.Next(60, 181);
						ai[2] = (float)Main.rand.Next(-100, 101) * 0.001f;
						npc.netUpdate = true;
						break;
					}
				}
			}
			return false;
		}
		ModNPC modNPC4 = npc.ModNPC;
		FallenBeholder coznix2 = (FallenBeholder)(object)((modNPC4 is FallenBeholder) ? modNPC4 : null);
		if (coznix2 != null && npc.target > -1)
		{
			Vector2 targetVel = ((Entity)Main.player[npc.target]).velocity * 0.5f;
			Vector2 targetPos2 = ((Entity)Main.player[npc.target]).Center + targetVel * 32f;
			npc.ai[0] = float.NegativeInfinity;
			npc.ai[1] = float.NegativeInfinity;
			npc.ai[2] = float.NegativeInfinity;
			npc.ai[3] = float.NegativeInfinity;
			((ModNPC)coznix2).AnimationType = 252;
			npc.dontTakeDamage = ai[0] == 0f;
			float num4 = ai[0];
			if (num4 != 0f)
			{
				if (num4 != 1f && num4 != 2f && num4 != 3f)
				{
					if (num4 != 4f)
					{
						if (num4 != 5f)
						{
							if (num4 == 6f)
							{
								((Entity)npc).position = ((Entity)npc).position + targetVel;
								npc.ai[3] = -60f;
								if (ai[1] < 20f)
								{
									((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(1f, 0f, ai[1] / 20f);
								}
								else if (ai[1] < 30f)
								{
									float mult2 = (death ? 1f : 1.2f);
									if (ai[1] == 20f)
									{
										if ((double)npc.life < (double)npc.lifeMax * 0.6)
										{
											if (Main.netMode != 1)
											{
												IEntitySource source_FromAI3 = ((Entity)npc).GetSource_FromAI((string)null);
												int type = thorium.Find<ModProjectile>("LaserCloud").Type;
												Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 3f * mult2, 0f, type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
												Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -3f * mult2, 0f, type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
											}
										}
										else
										{
											if (Main.netMode != 1)
											{
												IEntitySource source = ((Entity)npc).GetSource_FromAI((string)null);
												int type2 = thorium.Find<ModProjectile>("SoulSteal").Type;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 7.5f * mult2, 0f, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -7.5f * mult2, 0f, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 0f, 7.5f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 0f, -7.5f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 6f * mult2, 6f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -6f * mult2, 6f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 6f * mult2, -6f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -6f * mult2, -6f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 4f * mult2, 2f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -4f * mult2, -2f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 4f * mult2, -2f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -4f * mult2, 2f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 2f * mult2, 4f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -2f * mult2, -4f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 2f * mult2, -4f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
												Main.projectile[Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -2f * mult2, 4f * mult2, type2, 30, 0f, Main.myPlayer, 0f, 0f, 0f)].timeLeft = 900;
											}
											SoundEngine.PlaySound(ref ThoriumSounds.VoidExplosion, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
										}
									}
									((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
								}
								if ((ai[1] += 1f) > 30f)
								{
									ai[0] = 0f;
									ai[1] = 0f;
									ai[2] = 0f;
									npc.netUpdate = true;
								}
							}
						}
						else
						{
							((Entity)npc).position = ((Entity)npc).position + targetVel;
							if (ai[1] < 20f)
							{
								((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(1f, 0f, ai[1] / 20f);
							}
							else if (ai[1] < 30f)
							{
								((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
								((ModNPC)coznix2).AnimationType = 388;
								npc.spriteDirection = Math.Sign(targetPos2.X - ((Entity)npc).Center.X);
								npc.rotation = Utils.ToRotation(targetPos2 - ((Entity)npc).Center);
								if (npc.spriteDirection < 0)
								{
									npc.rotation += (float)Math.PI;
								}
								if (ai[1] == 20f && Main.netMode != 1)
								{
									for (int k = -1; k <= 1; k++)
									{
										if (k == 0 || death)
										{
											IEntitySource source_FromAI4 = ((Entity)npc).GetSource_FromAI((string)null);
											Vector2 center2 = ((Entity)npc).Center;
											Vector2 val4 = new Vector2(84f * (float)npc.spriteDirection, -24f);
											double num5 = npc.rotation;
											val = default(Vector2);
											Vector2 val5 = center2 + Utils.RotatedBy(val4, num5, val);
											Vector2 val6 = Vector2.Normalize(targetPos2 - ((Entity)npc).Center);
											double num6 = (float)Math.PI / 4f * (float)k * 0.6f;
											val = default(Vector2);
											Projectile.NewProjectile(source_FromAI4, val5, Utils.RotatedBy(val6, num6, val) * 5f, thorium.Find<ModProjectile>("DoomBeholderBeam").Type, 40, 0f, Main.myPlayer, 0f, 0f, 0f);
										}
									}
								}
							}
							if ((ai[1] += 1f) > 30f)
							{
								ai[0] = 0f;
								ai[1] = 0f;
								ai[2] = 0f;
								npc.netUpdate = true;
							}
						}
					}
					else
					{
						((Entity)npc).position = ((Entity)npc).position + targetVel;
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.96f;
						if ((ai[1] += 1f) > 60f)
						{
							ai[0] += 1f;
							if ((double)npc.life < (double)npc.lifeMax * 0.8)
							{
								ai[0] += 1f;
							}
							ai[1] = 0f;
							npc.netUpdate = true;
						}
					}
				}
				else
				{
					if (ai[1] < 20f)
					{
						if (ai[1] > 15f)
						{
							((ModNPC)coznix2).AnimationType = 388;
							((Entity)npc).velocity = ((Entity)npc).velocity + Vector2.Normalize(targetPos2 - ((Entity)npc).Center);
							npc.rotation = Utils.ToRotation(((Entity)npc).velocity);
							npc.spriteDirection = Math.Sign(((Entity)npc).velocity.X);
							if (npc.spriteDirection < 0)
							{
								npc.rotation += (float)Math.PI;
							}
						}
						((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(1f, 0f, ai[1] / 20f);
						((Entity)npc).position = ((Entity)npc).position + targetVel;
					}
					else if (ai[1] == 20f)
					{
						((ModNPC)coznix2).AnimationType = 388;
						coznix2.afterImage = 40;
						ai[2] = Utils.ToRotation(targetPos2 - ((Entity)npc).Center);
						npc.netUpdate = true;
					}
					else if (ai[1] < 60f)
					{
						((ModNPC)coznix2).AnimationType = 388;
						if (ai[1] > 55f)
						{
							((Entity)npc).velocity = Vector2.SmoothStep(Utils.ToRotationVector2(ai[2]) * 16f, Vector2.UnitX * (float)Math.Sign(Utils.ToRotationVector2(ai[2]).X), (ai[1] - 55f) / 5f);
						}
						else
						{
							((Entity)npc).velocity = Utils.ToRotationVector2(ai[2]) * 16f;
						}
						npc.spriteDirection = Math.Sign(((Entity)npc).velocity.X);
						npc.rotation = ai[2];
						if (npc.spriteDirection < 0)
						{
							npc.rotation += (float)Math.PI;
						}
					}
					if ((ai[1] += 1f) > 60f)
					{
						coznix2.afterImage = 0;
						ai[0] += 1f;
						ai[1] = 0f;
						ai[2] = 0f;
						npc.netUpdate = true;
					}
				}
			}
			else
			{
				if (ai[1] < 60f && npc.alpha < 255)
				{
					npc.alpha += 5;
				}
				if (ai[1] > 60f && npc.alpha > 0)
				{
					npc.alpha -= 5;
				}
				if (ai[1] == 60f)
				{
					((Entity)npc).Center = targetPos2 - new Vector2((float)npc.spriteDirection * -420f, 120f);
					npc.netUpdate = true;
				}
				((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity * ((!death) ? 0.125f : (Main.masterMode ? 0.5f : 0.25f));
				if ((ai[1] += 1f) > 120f)
				{
					npc.ai[0] = 1f;
					ai[0] += 1f;
					ai[1] = 0f;
					npc.netUpdate = true;
				}
			}
			return true;
		}
		ModNPC modNPC5 = npc.ModNPC;
		FallenBeholder2 coznix3 = (FallenBeholder2)(object)((modNPC5 is FallenBeholder2) ? modNPC5 : null);
		if (coznix3 != null && npc.target > -1)
		{
			Vector2 targetPos3 = ((Entity)Main.player[npc.target]).Center + ((Entity)Main.player[npc.target]).velocity * 3f;
			npc.ai[1] = 0f;
			npc.ai[2] = 0f;
			npc.ai[3] = 0f;
			((ModNPC)coznix3).AnimationType = 252;
			float num4 = ai[0];
			if (num4 != 1f && num4 != 2f && num4 != 4f && num4 != 5f)
			{
				if (num4 != 3f)
				{
					if (num4 != 6f)
					{
						if ((ai[1] += 1f) > 60f)
						{
							ai[0] = 1f;
							ai[1] = 0f;
							npc.netUpdate = true;
						}
					}
					else
					{
						if (ai[1] < 20f)
						{
							((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(1f, 0f, ai[1] / 20f);
						}
						else if (ai[1] == 20f)
						{
							npc.ai[3] = 360f;
							if (Main.netMode != 1)
							{
								IEntitySource source_FromAI5 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center3 = ((Entity)npc).Center;
								Vector2 val7 = new Vector2(84f * (float)npc.spriteDirection, -24f);
								double num7 = npc.rotation;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI5, center3 + Utils.RotatedBy(val7, num7, val), Vector2.Normalize(targetPos3 - ((Entity)npc).Center) * 5f, thorium.Find<ModProjectile>("DoomBeholderBeam").Type, 40, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						else if (ai[1] < 30f)
						{
							((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
							((ModNPC)coznix3).AnimationType = 388;
							npc.spriteDirection = Math.Sign(targetPos3.X - ((Entity)npc).Center.X);
							npc.rotation = Utils.ToRotation(targetPos3 - ((Entity)npc).Center);
							if (npc.spriteDirection < 0)
							{
								npc.rotation += (float)Math.PI;
							}
						}
						if ((ai[1] += 1f) > 30f)
						{
							ai[0] = 0f;
							ai[1] = 0f;
							ai[2] = 0f;
							npc.netUpdate = true;
						}
					}
				}
				else
				{
					if (ai[1] < 20f)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(1f, 0f, ai[1] / 20f);
					}
					else if (ai[1] == 20f)
					{
						if (Main.netMode != 1)
						{
							for (int l = -1; l <= 1; l++)
							{
								IEntitySource source_FromAI6 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center4 = ((Entity)npc).Center;
								Vector2 val8 = new Vector2(84f * (float)npc.spriteDirection, -24f);
								double num8 = npc.rotation;
								val = default(Vector2);
								Vector2 val9 = center4 + Utils.RotatedBy(val8, num8, val);
								Vector2 val10 = Vector2.Normalize(targetPos3 - ((Entity)npc).Center);
								double num9 = (float)Math.PI / 4f * (float)l * 0.6f;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI6, val9, Utils.RotatedBy(val10, num9, val) * 5f, thorium.Find<ModProjectile>("DoomBeholderBeam").Type, 40, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
					}
					else if (ai[1] < 30f)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
						((ModNPC)coznix3).AnimationType = 388;
						npc.spriteDirection = Math.Sign(targetPos3.X - ((Entity)npc).Center.X);
						npc.rotation = Utils.ToRotation(targetPos3 - ((Entity)npc).Center);
						if (npc.spriteDirection < 0)
						{
							npc.rotation += (float)Math.PI;
						}
					}
					if ((ai[1] += 1f) > 30f)
					{
						ai[0] += 1f;
						ai[1] = 0f;
						ai[2] = 0f;
						npc.netUpdate = true;
					}
				}
			}
			else
			{
				if (ai[1] < 20f)
				{
					if (ai[1] > 15f)
					{
						((ModNPC)coznix3).AnimationType = 388;
						((Entity)npc).velocity = ((Entity)npc).velocity + Vector2.Normalize(targetPos3 - ((Entity)npc).Center);
						npc.rotation = Utils.ToRotation(((Entity)npc).velocity);
						npc.spriteDirection = Math.Sign(((Entity)npc).velocity.X);
						if (npc.spriteDirection < 0)
						{
							npc.rotation += (float)Math.PI;
						}
					}
					((Entity)npc).velocity = ((Entity)npc).velocity * MathHelper.Lerp(1f, 0f, ai[1] / 20f);
				}
				else if (ai[1] == 20f)
				{
					((ModNPC)coznix3).AnimationType = 388;
					ai[2] = Utils.ToRotation(targetPos3 - ((Entity)npc).Center);
					npc.netUpdate = true;
				}
				else if (ai[1] < 60f)
				{
					((ModNPC)coznix3).AnimationType = 388;
					if (ai[1] > 55f)
					{
						((Entity)npc).velocity = Vector2.SmoothStep(Utils.ToRotationVector2(ai[2]) * 16f, Vector2.UnitX * (float)Math.Sign(Utils.ToRotationVector2(ai[2]).X), (ai[1] - 55f) / 5f);
					}
					else
					{
						((Entity)npc).velocity = Utils.ToRotationVector2(ai[2]) * 16f;
					}
					npc.spriteDirection = Math.Sign(((Entity)npc).velocity.X);
					npc.rotation = ai[2];
					if (npc.spriteDirection < 0)
					{
						npc.rotation += (float)Math.PI;
					}
				}
				if ((ai[1] += 1f) > 60f)
				{
					ai[0] += 1f;
					ai[1] = 0f;
					ai[2] = 0f;
					npc.netUpdate = true;
				}
			}
			return true;
		}
		ModNPC modNPC6 = npc.ModNPC;
		SlagFury slag = (SlagFury)(object)((modNPC6 is SlagFury) ? modNPC6 : null);
		if (slag != null && npc.target > -1 && npc.ai[3] == 3f)
		{
			Vector2 shootDir2 = Vector2.Normalize(((Entity)Main.player[npc.target]).Center + ((Entity)Main.player[npc.target]).velocity * ((ai[0] < 35f) ? 20f : 0f) - ((Entity)npc).Center);
			if (!slag.phase2 && !slag.phase3)
			{
				if (((PrimordialBase)slag).AttackTimer > 20)
				{
					float num4 = ai[0];
					if (num4 != 2f && num4 != 6f)
					{
						if (num4 != 4f && num4 != 8f)
						{
							if (num4 == 10f)
							{
								((PrimordialBase)slag).Animation = 2;
								SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
								if (Main.netMode != 1)
								{
									for (int m = -2; m <= 2; m++)
									{
										IEntitySource source_FromAI7 = ((Entity)npc).GetSource_FromAI((string)null);
										Vector2 center5 = ((Entity)npc).Center;
										double num10 = (float)m * ((float)Math.PI / 4f) * 0.4f;
										val = default(Vector2);
										Projectile.NewProjectile(source_FromAI7, center5, Utils.RotatedBy(shootDir2, num10, val) * 15f, thorium.Find<ModProjectile>("FlamePulsePro").Type, 45, 0f, Main.myPlayer, -1f, 0f, 24f);
									}
								}
							}
							else
							{
								((PrimordialBase)slag).Animation = 0;
							}
						}
						else
						{
							((PrimordialBase)slag).Animation = 1;
							if (Main.netMode != 1)
							{
								for (int n = -2; n < 2; n++)
								{
									IEntitySource source_FromAI8 = ((Entity)npc).GetSource_FromAI((string)null);
									Vector2 center6 = ((Entity)npc).Center;
									double num11 = ((float)n + 0.5f) * ((float)Math.PI / 4f) * 0.4f;
									val = default(Vector2);
									Projectile.NewProjectile(source_FromAI8, center6, Utils.RotatedBy(shootDir2, num11, val) * 7f, thorium.Find<ModProjectile>("FlameLash").Type, 35, 0f, Main.myPlayer, 0f, 0f, 16f);
								}
							}
						}
					}
					else
					{
						((PrimordialBase)slag).Animation = 1;
						if (Main.netMode != 1)
						{
							for (int num12 = -1; num12 <= 1; num12++)
							{
								IEntitySource source_FromAI9 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center7 = ((Entity)npc).Center;
								double num13 = (float)num12 * ((float)Math.PI / 4f) * 0.4f;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI9, center7, Utils.RotatedBy(shootDir2, num13, val) * 7f, thorium.Find<ModProjectile>("FlameLash").Type, 35, 0f, Main.myPlayer, 0f, 0f, 16f);
							}
						}
					}
					if ((ai[0] += 1f) > 10f)
					{
						ai[0] = 0f;
					}
					((PrimordialBase)slag).AttackTimer = 0;
				}
			}
			else if (slag.phase2 && !slag.phase3)
			{
				if (((PrimordialBase)slag).AttackTimer > 10)
				{
					float num4 = ai[0];
					if (num4 != 4f && num4 != 8f && num4 != 12f && num4 != 20f)
					{
						if (num4 != 16f && num4 != 24f)
						{
							if (num4 != 30f && num4 != 31f && num4 != 32f && num4 != 33f && num4 != 34f)
							{
								if (num4 != 35f)
								{
									if (num4 == 40f)
									{
										((PrimordialBase)slag).Animation = 1;
										if (Main.netMode != 1)
										{
											for (int num14 = -1; num14 <= 1; num14 += 2)
											{
												IEntitySource source_FromAI10 = ((Entity)npc).GetSource_FromAI((string)null);
												Vector2 center8 = ((Entity)npc).Center;
												double num15 = (float)num14 * ((float)Math.PI / 4f) * 0.4f;
												val = default(Vector2);
												Projectile.NewProjectile(source_FromAI10, center8, Utils.RotatedBy(shootDir2, num15, val) * 7f, ModLoader.GetMod("CalamityMod").Find<ModProjectile>("HolyFire2").Type, 35, 0f, Main.myPlayer, 0f, 0f, 0f);
											}
										}
									}
									else
									{
										((PrimordialBase)slag).Animation = 0;
									}
								}
								else
								{
									((PrimordialBase)slag).Animation = 2;
									Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center, shootDir2, 12f, 10f, 20, 1600f, "Slag Fury Mega Blast"));
									if (Main.netMode != 1)
									{
										Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, shootDir2, ModLoader.GetMod("CalamityMod").Find<ModProjectile>("HolyBlast").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
								}
							}
							else
							{
								((PrimordialBase)slag).Animation = 1;
							}
						}
						else
						{
							((PrimordialBase)slag).Animation = 2;
							if (Main.netMode != 1)
							{
								for (int num16 = -2; num16 <= 2; num16++)
								{
									IEntitySource source_FromAI11 = ((Entity)npc).GetSource_FromAI((string)null);
									Vector2 center9 = ((Entity)npc).Center;
									double num17 = (float)num16 * ((float)Math.PI / 4f) * 0.5f;
									val = default(Vector2);
									Projectile.NewProjectile(source_FromAI11, center9, Utils.RotatedBy(shootDir2, num17, val) * 10f, thorium.Find<ModProjectile>("FlameNova").Type, 45, 0f, Main.myPlayer, 0f, 0f, 16f);
								}
							}
						}
					}
					else
					{
						((PrimordialBase)slag).Animation = 1;
						SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							for (int num18 = -1; num18 <= 1; num18++)
							{
								IEntitySource source_FromAI12 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center10 = ((Entity)npc).Center;
								double num19 = (float)num18 * ((float)Math.PI / 4f) * 0.3f;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI12, center10, Utils.RotatedBy(shootDir2, num19, val) * 15f, thorium.Find<ModProjectile>("FlamePulsePro").Type, 35, 0f, Main.myPlayer, -1f, 0f, 16f);
							}
						}
					}
					if ((ai[0] += 1f) > 40f)
					{
						ai[0] = 0f;
					}
					((PrimordialBase)slag).AttackTimer = 0;
				}
				if (ai[0] > 30f)
				{
					if (ai[0] < 35f)
					{
						Vector2 spawnPos = Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height);
						GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)npc).Center + spawnPos, spawnPos * -0.01f, false, 4, 1.25f, new Color(255, 186, 0), false, false), false, (GeneralDrawLayer?)null);
					}
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
					((PrimordialBase)slag).followIntensity = 0f;
				}
			}
			else if (slag.phase2 && slag.phase3 && ((PrimordialBase)slag).AttackTimer > 20 && ((PrimordialBase)slag).AttackTimer < 239)
			{
				float num4 = ai[0];
				if (num4 != 2f && num4 != 10f)
				{
					if (num4 == 6f)
					{
						((PrimordialBase)slag).Animation = 2;
						SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							for (int num20 = -2; num20 <= 2; num20++)
							{
								IEntitySource source_FromAI13 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center11 = ((Entity)npc).Center;
								double num21 = (float)num20 * ((float)Math.PI / 4f) * 0.5f;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI13, center11, Utils.RotatedBy(shootDir2, num21, val) * 10f, thorium.Find<ModProjectile>("FlamePulsePro").Type, 45, 0f, Main.myPlayer, -1f, 0f, 16f);
							}
						}
					}
					else
					{
						((PrimordialBase)slag).Animation = 0;
					}
				}
				else
				{
					((PrimordialBase)slag).Animation = 1;
					if (Main.netMode != 1)
					{
						for (int num22 = -1; num22 <= 1; num22++)
						{
							IEntitySource source_FromAI14 = ((Entity)npc).GetSource_FromAI((string)null);
							Vector2 center12 = ((Entity)npc).Center;
							double num23 = (float)num22 * ((float)Math.PI / 4f) * 0.3f;
							val = default(Vector2);
							Projectile.NewProjectile(source_FromAI14, center12, Utils.RotatedBy(shootDir2, num23, val) * 15f, thorium.Find<ModProjectile>("FlameNova").Type, 35, 0f, Main.myPlayer, 0f, 0f, 16f);
						}
					}
				}
				if ((ai[0] += 1f) > 12f)
				{
					ai[0] = 0f;
					((PrimordialBase)slag).AttackTimer = 239;
				}
				else
				{
					((PrimordialBase)slag).AttackTimer = 0;
				}
			}
			if (((PrimordialBase)slag).followIntensity == 1.2f || ((PrimordialBase)slag).followIntensity == 1.4f || ((PrimordialBase)slag).followIntensity == 1.75f)
			{
				((PrimordialBase)slag).followIntensity = ((PrimordialBase)slag).followIntensity + (death ? 0.5f : 0.25f);
			}
			return true;
		}
		ModNPC modNPC7 = npc.ModNPC;
		Aquaius aqua = (Aquaius)(object)((modNPC7 is Aquaius) ? modNPC7 : null);
		if (aqua != null && npc.target > -1 && npc.ai[3] == 3f)
		{
			Vector2 shootDir3 = Vector2.Normalize(((Entity)Main.player[npc.target]).Center + ((Entity)Main.player[npc.target]).velocity * (aqua.phase3 ? 12f : 6f) - ((Entity)npc).Center);
			if (!aqua.phase2 && !aqua.phase3 && !aqua.phase4)
			{
				if (((PrimordialBase)aqua).AttackTimer == 60)
				{
					ai[0] += 1f;
					if (ai[0] < 6f && Main.netMode != 1)
					{
						for (int num24 = -1; num24 <= 1; num24++)
						{
							IEntitySource source_FromAI15 = ((Entity)npc).GetSource_FromAI((string)null);
							Vector2 center13 = ((Entity)npc).Center;
							double num25 = (float)num24 * ((float)Math.PI / 4f);
							val = default(Vector2);
							Projectile.NewProjectile(source_FromAI15, center13, Utils.RotatedBy(shootDir3, num25, val) * 15f, thorium.Find<ModProjectile>("AquaSplash").Type, 50, 0f, Main.myPlayer, 0f, 0f, Utils.ToRotation(shootDir3) + 1000f + (float)Math.PI * 2f);
						}
					}
					((PrimordialBase)aqua).AttackTimer = 0;
				}
				if (ai[0] == 6f)
				{
					if ((ai[1] += 1f) > 120f)
					{
						ai[0] = 0f;
						ai[1] = 0f;
						((PrimordialBase)aqua).Animation = 0;
					}
					if (ai[1] < 60f)
					{
						((PrimordialBase)aqua).Animation = 1;
						Vector2 spawnPos2 = Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height);
						GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)npc).Center + spawnPos2, spawnPos2 * 0.01f, false, 4, 1.25f, new Color(140, 207, 255), false, false), false, (GeneralDrawLayer?)null);
					}
					else
					{
						if (ai[1] == 60f && Main.netMode != 1)
						{
							for (int num26 = 0; num26 < 18; num26++)
							{
								IEntitySource source_FromAI16 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center14 = ((Entity)npc).Center;
								double num27 = (float)num26 * ((float)Math.PI * 2f) / 18f;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI16, center14, Utils.RotatedBy(shootDir3, num27, val) * 8f, thorium.Find<ModProjectile>("GraniteCharge").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						((PrimordialBase)aqua).Animation = 2;
					}
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
					((PrimordialBase)aqua).followIntensity = 0f;
					((PrimordialBase)aqua).AttackTimer = 0;
				}
				else
				{
					((PrimordialBase)aqua).Animation = 0;
				}
			}
			else if (aqua.phase2 && !aqua.phase3 && !aqua.phase4)
			{
				if (((PrimordialBase)aqua).AttackTimer < 539)
				{
					((PrimordialBase)aqua).AttackTimer = 1;
					if ((ai[1] += 1f) > 60f)
					{
						ai[1] = 0f;
						if ((ai[2] += 1f) > 9f)
						{
							ai[2] = 0f;
							((PrimordialBase)aqua).AttackTimer = 539;
						}
						if (Main.netMode != 1)
						{
							for (int num28 = -1; num28 <= 1; num28++)
							{
								IEntitySource source_FromAI17 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center15 = ((Entity)npc).Center;
								double num29 = (float)num28 * ((float)Math.PI / 4f);
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI17, center15, Utils.RotatedBy(shootDir3, num29, val) * 15f, thorium.Find<ModProjectile>("AquaSplash").Type, 50, 0f, Main.myPlayer, 0f, 0f, Utils.ToRotation(shootDir3) + 1000f + (float)Math.PI * 2f);
							}
						}
					}
				}
			}
			else if (aqua.phase2 && aqua.phase3 && !aqua.phase4)
			{
				if (((PrimordialBase)aqua).AttackTimer < 239)
				{
					((PrimordialBase)aqua).AttackTimer = 1;
					if ((ai[1] += 1f) > 45f)
					{
						ai[1] = 0f;
						if ((ai[2] += 1f) > 6f)
						{
							ai[2] = 0f;
							((PrimordialBase)aqua).AttackTimer = 239;
						}
						if (Main.netMode != 1)
						{
							for (int num30 = -2; num30 <= 2; num30++)
							{
								IEntitySource source_FromAI18 = ((Entity)npc).GetSource_FromAI((string)null);
								Vector2 center16 = ((Entity)npc).Center;
								double num31 = (float)num30 * ((float)Math.PI / 4f) * 0.8f;
								val = default(Vector2);
								Projectile.NewProjectile(source_FromAI18, center16, Utils.RotatedBy(shootDir3, num31, val) * 15f, thorium.Find<ModProjectile>("AquaSplash").Type, 50, 0f, Main.myPlayer, 0f, 0f, Utils.ToRotation(shootDir3) + 1000f + (float)Math.PI * 2f);
							}
						}
					}
				}
			}
			else if (aqua.phase2 && aqua.phase3 && aqua.phase4 && ((PrimordialBase)aqua).AttackTimer < 239)
			{
				((PrimordialBase)aqua).AttackTimer = 1;
				if ((ai[1] += 1f) > 45f)
				{
					ai[1] = 0f;
					if ((ai[2] += 1f) > 5f)
					{
						ai[2] = 0f;
						((PrimordialBase)aqua).AttackTimer = 239;
					}
					if (Main.netMode != 1)
					{
						for (int num32 = -3; num32 <= 3; num32++)
						{
							IEntitySource source_FromAI19 = ((Entity)npc).GetSource_FromAI((string)null);
							Vector2 center17 = ((Entity)npc).Center;
							double num33 = (float)num32 * ((float)Math.PI / 4f) * 0.6f;
							val = default(Vector2);
							Projectile.NewProjectile(source_FromAI19, center17, Utils.RotatedBy(shootDir3, num33, val) * 15f, thorium.Find<ModProjectile>("AquaSplash").Type, 50, 0f, Main.myPlayer, 0f, 0f, Utils.ToRotation(shootDir3) + 1000f + (float)Math.PI * 2f);
						}
					}
				}
			}
			if (((PrimordialBase)aqua).followIntensity == 1.3f || ((PrimordialBase)aqua).followIntensity == 1.45f || ((PrimordialBase)aqua).followIntensity == 1.5f)
			{
				((PrimordialBase)aqua).followIntensity = ((PrimordialBase)aqua).followIntensity + (death ? 0.175f : 0.125f);
			}
			return true;
		}
		ModNPC modNPC8 = npc.ModNPC;
		Omnicide omni = (Omnicide)(object)((modNPC8 is Omnicide) ? modNPC8 : null);
		if (omni != null && npc.ai[3] == 3f)
		{
			if (((PrimordialBase)omni).phasing && omni.phase2 && !omni.phase3 && ai[2] > 3f)
			{
				ai[2] -= 3f;
			}
			if (omni.afterImage == 20 && npc.target > -1 && ai[0] == 0f)
			{
				ai[0] = 1f;
				ai[1] = Utils.ToRotation(((Entity)Main.player[npc.target]).Center + ((Entity)Main.player[npc.target]).velocity * 10f - ((Entity)npc).Center);
				if ((ai[2] += 1f) > ((omni.phase2 && !omni.phase3) ? 6f : 3f))
				{
					ai[2] = 0f;
				}
				else if (ai[2] == 3f || ai[2] == 6f)
				{
					omni.afterImage *= 3;
				}
			}
			if (omni.afterImage > 0)
			{
				Color flameColor = default(Color);
				((Color)(ref flameColor))._002Ector(182, 255, 0);
				if (ai[2] != 3f && ai[2] != 6f)
				{
					if (omni.afterImage > 5)
					{
						((Entity)npc).velocity = Utils.ToRotationVector2(ai[1]) * ((!death) ? 18f : (omni.phase3 ? 32f : (omni.phase2 ? 28f : 24f)));
					}
					else
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.95f;
					}
					Vector2 val11 = ((Entity)npc).Center + ((Entity)npc).velocity * 0.5f;
					Vector2 val12 = Utils.SafeNormalize(((Entity)npc).velocity, ((Entity)npc).oldVelocity);
					double num34 = MathHelper.ToRadians(80f);
					val = default(Vector2);
					Vector2 val13 = val11 + Utils.RotatedBy(val12, num34, val) * ((Entity)npc).Size * 0.5f;
					Vector2 velocity2 = ((Entity)npc).velocity;
					double num35 = MathHelper.ToRadians(170f);
					val = default(Vector2);
					GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(val13, Utils.RotatedBy(velocity2, num35, val), false, 4, 1.25f, flameColor, false, false), false, (GeneralDrawLayer?)null);
					Vector2 val14 = ((Entity)npc).Center + ((Entity)npc).velocity * 0.5f;
					Vector2 val15 = Utils.SafeNormalize(((Entity)npc).velocity, ((Entity)npc).oldVelocity);
					double num36 = MathHelper.ToRadians(-80f);
					val = default(Vector2);
					Vector2 val16 = val14 + Utils.RotatedBy(val15, num36, val) * ((Entity)npc).Size * 0.5f;
					Vector2 velocity3 = ((Entity)npc).velocity;
					double num37 = MathHelper.ToRadians(-170f);
					val = default(Vector2);
					GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(val16, Utils.RotatedBy(velocity3, num37, val), false, 4, 1.25f, flameColor, false, false), false, (GeneralDrawLayer?)null);
					GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)npc).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height) * 0.5f - ((Entity)npc).velocity, ((Entity)npc).velocity * 0.5f, false, 4, 1.25f, flameColor, false, false), false, (GeneralDrawLayer?)null);
				}
				else if (omni.phase3 || ai[2] == 6f)
				{
					if (omni.afterImage < 40 && omni.afterImage % 2 == 0)
					{
						for (int num38 = 0; num38 < 6; num38++)
						{
							Vector2 center18 = ((Entity)npc).Center;
							Vector2 val17 = new Vector2(64f * (float)(40 - omni.afterImage) / 2f, (omni.afterImage % 4 == 0) ? 12f : (-12f));
							double num39 = ai[1] + (float)num38 / 6f * ((float)Math.PI * 2f);
							val = default(Vector2);
							Vector2 spawnPos3 = center18 + Utils.RotatedBy(val17, num39, val);
							SoundStyle item = SoundID.Item62;
							((SoundStyle)(ref item)).Volume = 0.1f;
							((SoundStyle)(ref item)).Pitch = -0.4f;
							SoundEngine.PlaySound(ref item, (Vector2?)spawnPos3, (SoundUpdateCallback)null);
							CameraModifierStack cameraModifiers = Main.instance.CameraModifiers;
							Vector2 val18 = new Vector2(0f, (omni.afterImage % 4 == 0) ? 1f : (-1f));
							double num40 = ai[1] + (float)num38 / 6f * ((float)Math.PI * 2f);
							val = default(Vector2);
							cameraModifiers.Add((ICameraModifier)new PunchCameraModifier(spawnPos3, Utils.RotatedBy(val18, num40, val), 12f, 10f, 20, 540f, "OmnicideExplosion_" + num38 + "_" + omni.afterImage));
							if (Main.netMode != 1)
							{
								Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), spawnPos3, Vector2.Zero, thorium.Find<ModProjectile>("RagFinish4").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
					}
					else if (omni.afterImage > 40)
					{
						Vector2 spawnPos4 = Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height);
						GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)npc).Center + spawnPos4, spawnPos4 * -0.01f, false, 4, 1.25f, flameColor, false, false), false, (GeneralDrawLayer?)null);
					}
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
				}
				else
				{
					if (Main.netMode != 1 && omni.afterImage > 20 && omni.afterImage % 4 == 0)
					{
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.ToRotationVector2(ai[1] - MathHelper.ToRadians((float)omni.afterImage - 61.5f) * 3f) * 16f, thorium.Find<ModProjectile>("DreadSpiritPro").Type, 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.ToRotationVector2(ai[1] + MathHelper.ToRadians((float)omni.afterImage - 61.5f) * 3f) * 16f, thorium.Find<ModProjectile>("DreadSpiritPro").Type, 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					Vector2 spawnPos5 = Utils.NextVector2Circular(Main.rand, (float)((Entity)npc).width, (float)((Entity)npc).height);
					GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)npc).Center + spawnPos5, spawnPos5 * 0.01f, false, 4, 1.25f, flameColor, false, false), false, (GeneralDrawLayer?)null);
					((Entity)npc).velocity = ((Entity)npc).velocity * 0f;
				}
				((PrimordialBase)omni).followIntensity = 0f;
			}
			else if (ai[0] == 1f)
			{
				ai[0] = 0f;
				ai[1] = 0f;
				omni.afterImage = 0;
			}
			else if (((PrimordialBase)omni).followIntensity == 1.15f)
			{
				((PrimordialBase)omni).followIntensity = ((PrimordialBase)omni).followIntensity + 0.15f;
			}
			else if (((PrimordialBase)omni).followIntensity == 1.4f || ((PrimordialBase)omni).followIntensity == 1.75f)
			{
				((PrimordialBase)omni).followIntensity = ((PrimordialBase)omni).followIntensity + (death ? 0.25f : 1.15f);
			}
			return true;
		}
		if (npc.ModNPC is DreamEater)
		{
			if (death && npc.target > -1 && ((Entity)npc).Distance(((Entity)Main.player[npc.target]).Center) < 650f && npc.ai[1] % 30f == 0f && npc.ai[1] > 0f && npc.ai[1] < 240f && ((Entity)npc).velocity != Vector2.Zero)
			{
				((Entity)npc).velocity = ((Entity)npc).velocity * (death ? 1.4f : 1.2f);
			}
			if (npc.ai[0] == 3f && npc.ai[1] == 0f && Main.netMode != 1)
			{
				for (int num41 = 0; num41 < 25; num41++)
				{
					IEntitySource source_FromAI20 = ((Entity)npc).GetSource_FromAI((string)null);
					Vector2 center19 = ((Entity)npc).Center;
					Vector2 unitX = Vector2.UnitX;
					double num42 = (float)num41 / 25f * ((float)Math.PI * 2f);
					val = default(Vector2);
					Projectile.NewProjectile(source_FromAI20, center19, Utils.RotatedBy(unitX, num42, val) * 6f, thorium.Find<ModProjectile>("LucidMiasma").Type, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			return true;
		}
		return false;
	}

	public override void AI(NPC npc)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Mod thorium = default(Mod);
		if (!ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			return;
		}
		bool revenge = CalamityWorld.revenge;
		bool death = CalamityWorld.death;
		if (!revenge)
		{
			return;
		}
		ref float[] ai = ref npc.GetGlobalNPC<CalamityGlobalNPC>().newAI;
		if (UpdateCustomAIs(npc, ref ai, death, thorium))
		{
			return;
		}
		if (npc.noTileCollide)
		{
			((Entity)npc).position = ((Entity)npc).position + ((Entity)npc).velocity * ((!death) ? 0.125f : (Main.masterMode ? 0.5f : 0.25f));
		}
		if (!(Main.getGoodWorld && death) && !((ai[3] += 1f) > (float)((!death) ? 4 : (Main.getGoodWorld ? 1 : 2))))
		{
			return;
		}
		ModNPC modNPC = npc.ModNPC;
		if (modNPC != null && modNPC.PreAI())
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (modNPC2 != null)
			{
				modNPC2.AI();
			}
			UpdateCustomAIs(npc, ref ai, death, thorium);
		}
		ModNPC modNPC3 = npc.ModNPC;
		if (modNPC3 != null)
		{
			modNPC3.PostAI();
		}
		ai[3] = 0f;
	}
}
