using CalamityMod.NPCs.AquaticScourge;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace RagnarokMod.Common.GlobalNPCs;

public class BossDebuffImmunities : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == ModContent.NPCType<AquaticScourgeHead>();
	}

	public override void SetDefaults(NPC npc)
	{
		if (npc == ModContent.GetModNPC(ModContent.NPCType<AquaticScourgeHead>()).NPC)
		{
			Sets.SpecificDebuffImmunity[npc.type][ModContent.BuffType<Stunned>()] = true;
		}
	}
}
