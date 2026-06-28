using SpiritBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace SpiritBardHealer;

public class NPCDrops : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("SpiritMod");
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			if (npc.type != spirit.Find<ModNPC>("Scarabeus").Type && npc.type != spirit.Find<ModNPC>("Dusking").Type && npc.type != spirit.Find<ModNPC>("MoonWizard").Type && npc.type != spirit.Find<ModNPC>("AncientFlyer").Type)
			{
				return npc.type == spirit.Find<ModNPC>("ReachBoss").Type;
			}
			return true;
		}
		return false;
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule normalOnly = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "Scarabeus")
		{
			Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
			{
				ModContent.ItemType<GildedChakram>(),
				ModContent.ItemType<ScarabSong>()
			}), false);
		}
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "Dusking")
			{
				Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
				{
					ModContent.ItemType<AntumbralTip>(),
					ModContent.ItemType<DawnPhantom>(),
					ModContent.ItemType<DuskSerenade>()
				}), false);
			}
			else
			{
				ModNPC modNPC3 = npc.ModNPC;
				if (((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "MoonWizard")
				{
					Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
					{
						ModContent.ItemType<BolatilusShells>(),
						ModContent.ItemType<MoonGelStaff>(),
						ModContent.ItemType<MoonJellyJazz>()
					}), false);
				}
				else
				{
					ModNPC modNPC4 = npc.ModNPC;
					if (((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "AncientFlyer")
					{
						Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
						{
							ModContent.ItemType<Apostaracas>(),
							ModContent.ItemType<AvianBeak>(),
							ModContent.ItemType<Tashortinus>()
						}), false);
					}
					else
					{
						ModNPC modNPC5 = npc.ModNPC;
						if (((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "ReachBoss")
						{
							Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
							{
								ModContent.ItemType<Sporophyll>(),
								ModContent.ItemType<ThornBlow>(),
								ModContent.ItemType<LavenderAcupuncture>()
							}), false);
						}
					}
				}
			}
		}
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)normalOnly);
	}
}
