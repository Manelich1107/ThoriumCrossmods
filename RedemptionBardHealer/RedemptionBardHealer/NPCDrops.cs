using RedemptionBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace RedemptionBardHealer;

public class NPCDrops : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("Redemption");
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			if (npc.type != mor.Find<ModNPC>("Erhan").Type && npc.type != mor.Find<ModNPC>("Thorn").Type && npc.type != mor.Find<ModNPC>("Keeper").Type && npc.type != mor.Find<ModNPC>("SoI").Type && npc.type != mor.Find<ModNPC>("KS3").Type && npc.type != mor.Find<ModNPC>("OO").Type && npc.type != mor.Find<ModNPC>("PZ").Type)
			{
				return npc.type == mor.Find<ModNPC>("EaglecrestGolem").Type;
			}
			return true;
		}
		return false;
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "EaglecrestGolem")
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EaglecrestTambourine>(), 1, 1, 1));
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EaglecrestTomahawk>(), 1, 1, 1));
			return;
		}
		LeadingConditionRule normalOnly = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		ModNPC modNPC2 = npc.ModNPC;
		if (((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "Erhan")
		{
			Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<CrusadersWarHorn>(),
				ModContent.ItemType<HolyChalice>()
			}), false);
		}
		else
		{
			ModNPC modNPC3 = npc.ModNPC;
			if (((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "Thorn")
			{
				Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
				{
					ModContent.ItemType<TheTwig>(),
					ModContent.ItemType<LeafLyre>(),
					ModContent.ItemType<CursedSporeKnife>()
				}), false);
			}
			else
			{
				ModNPC modNPC4 = npc.ModNPC;
				if (((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "Keeper")
				{
					Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
					{
						ModContent.ItemType<HauntedGramophone>(),
						ModContent.ItemType<GroomsGift>()
					}), false);
				}
				else
				{
					ModNPC modNPC5 = npc.ModNPC;
					if (((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "SoI")
					{
						Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
						{
							ModContent.ItemType<BlackPlague>(),
							ModContent.ItemType<ReverseGeigerCounter>(),
							ModContent.ItemType<NoceboEffect>()
						}), false);
					}
					else
					{
						ModNPC modNPC6 = npc.ModNPC;
						if (((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "KS3")
						{
							Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
							{
								ModContent.ItemType<IonWind>(),
								ModContent.ItemType<RendingCoil>(),
								ModContent.ItemType<EMStabber>()
							}), false);
						}
						else
						{
							ModNPC modNPC7 = npc.ModNPC;
							if (((modNPC7 != null) ? ((ModType)modNPC7).Name : null) == "OO")
							{
								Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
								{
									ModContent.ItemType<Oboeterator>(),
									ModContent.ItemType<OmegaDefibrillator>(),
									ModContent.ItemType<ScorchingScalpel>()
								}), false);
							}
							else
							{
								ModNPC modNPC8 = npc.ModNPC;
								if (((modNPC8 != null) ? ((ModType)modNPC8).Name : null) == "PZ")
								{
									Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
									{
										ModContent.ItemType<HalfLife>(),
										ModContent.ItemType<RadiumGuitar>(),
										ModContent.ItemType<AtomSplitter>()
									}), false);
								}
							}
						}
					}
				}
			}
		}
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)normalOnly);
	}
}
