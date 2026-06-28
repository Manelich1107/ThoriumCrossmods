using System;
using CalamityMod;
using Terraria;
using Terraria.ModLoader;

namespace CalamityBardHealer;

public class NPCBalancing : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Mod.Name : null) == "ThoriumMod" && npc.aiStyle != 7 && npc.damage > 0)
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (modNPC2 == null || !((object)modNPC2).GetType().Namespace.StartsWith("ThoriumMod.NPCs.Boss"))
			{
				return ((object)npc.ModNPC)?.GetType().Namespace.StartsWith("ThoriumMod.NPCs") ?? false;
			}
		}
		return false;
	}

	public override void SetDefaults(NPC npc)
	{
		Mod calamity = default(Mod);
		if (ModContent.GetInstance<BalanceConfig>().defenseDamage && ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			calamity.Call(new object[3] { "SetDefenseDamageNPC", npc, true });
		}
		string name = "";
		string nspace = "";
		ModNPC n = npc.ModNPC;
		if (n == null)
		{
			return;
		}
		name = ((ModType)n).Name;
		nspace = ((object)n).GetType().Namespace;
		switch (name)
		{
		case "BlueHag":
			CalamityUtils.Calamity(npc).VulnerableToWater = false;
			CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
			break;
		case "GreenHag":
			CalamityUtils.Calamity(npc).VulnerableToHeat = true;
			CalamityUtils.Calamity(npc).VulnerableToSickness = false;
			break;
		case "RedHag":
			CalamityUtils.Calamity(npc).VulnerableToHeat = false;
			CalamityUtils.Calamity(npc).VulnerableToCold = true;
			CalamityUtils.Calamity(npc).VulnerableToWater = true;
			break;
		case "CyanHag":
			CalamityUtils.Calamity(npc).VulnerableToHeat = false;
			CalamityUtils.Calamity(npc).VulnerableToCold = false;
			CalamityUtils.Calamity(npc).VulnerableToSickness = true;
			CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
			break;
		case "InfernalHound":
		case "HellBringerMimic":
			CalamityUtils.Calamity(npc).VulnerableToCold = true;
			CalamityUtils.Calamity(npc).VulnerableToHeat = false;
			CalamityUtils.Calamity(npc).VulnerableToWater = true;
			break;
		default:
			if (!name.Contains("Lycan"))
			{
				if (name.Contains("Spider") || name.Contains("Gelatinous") || name == "Tarantula")
				{
					CalamityUtils.Calamity(npc).VulnerableToHeat = true;
					CalamityUtils.Calamity(npc).VulnerableToSickness = false;
					CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
				}
				else if (nspace.Contains("Earthen") || nspace.Contains("Granite"))
				{
					CalamityUtils.Calamity(npc).VulnerableToWater = true;
					CalamityUtils.Calamity(npc).VulnerableToHeat = false;
					CalamityUtils.Calamity(npc).VulnerableToSickness = false;
					CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
				}
				else if (nspace.Contains("Goblin"))
				{
					CalamityUtils.Calamity(npc).VulnerableToSickness = true;
					CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
				}
				else if (nspace.Contains("Martian"))
				{
					CalamityUtils.Calamity(npc).VulnerableToHeat = false;
					CalamityUtils.Calamity(npc).VulnerableToSickness = false;
					CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
				}
				else if (nspace.EndsWith("Blizzard") || name.StartsWith("Chill") || name.StartsWith("Frost") || name.StartsWith("Frozen") || name.StartsWith("Snow"))
				{
					CalamityUtils.Calamity(npc).VulnerableToHeat = true;
					CalamityUtils.Calamity(npc).VulnerableToCold = false;
				}
				else if (nspace.EndsWith("BloodMoon"))
				{
					CalamityUtils.Calamity(npc).VulnerableToHeat = true;
					CalamityUtils.Calamity(npc).VulnerableToSickness = false;
				}
				else if (nspace.EndsWith("Depths"))
				{
					if (name.Contains("Octopus") || name == "Hammerhead" || name == "GiantIsopod")
					{
						CalamityUtils.Calamity(npc).VulnerableToSickness = false;
					}
					else if (name.StartsWith("VoltEel"))
					{
						CalamityUtils.Calamity(npc).VulnerableToSickness = false;
						CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
					}
					else if (name.StartsWith("VoltEel"))
					{
						CalamityUtils.Calamity(npc).VulnerableToSickness = false;
						CalamityUtils.Calamity(npc).VulnerableToElectricity = false;
					}
					else
					{
						CalamityUtils.Calamity(npc).VulnerableToSickness = true;
						CalamityUtils.Calamity(npc).VulnerableToElectricity = true;
					}
					CalamityUtils.Calamity(npc).VulnerableToHeat = false;
					CalamityUtils.Calamity(npc).VulnerableToWater = false;
				}
				break;
			}
			goto case "MossWasp";
		case "MossWasp":
		case "MyceliumMimic":
			CalamityUtils.Calamity(npc).VulnerableToHeat = true;
			CalamityUtils.Calamity(npc).VulnerableToSickness = false;
			break;
		}
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return;
		}
		ModNPC n = npc.ModNPC;
		if (n != null && (((ModType)n).Name.StartsWith("FeedingFrenzy") || ((ModType)n).Name.StartsWith("VoltEel") || ((ModType)n).Name.StartsWith("AbyssalAngler") || ((ModType)n).Name == "VampireSquid" || ((ModType)n).Name == "CrownofThorns" || ((ModType)n).Name == "Kraken" || ((ModType)n).Name == "PutridSerpent" || ((ModType)n).Name == "Whale"))
		{
			DropHelper.AddIf((ILoot)(object)npcLoot, (Func<bool>)(() => NPC.downedGolemBoss), calamity.Find<ModItem>("ScoriaOre").Type, 1, 3, 9, true, (string)null);
		}
	}
}
