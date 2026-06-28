using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

/// <summary>
/// Contains buff immunity related additions and changes to all NPCs
/// </summary>
public class BuffImmunityGlobalNPC : GlobalNPC
{
	public bool buffImmunitiesSet;

	public override bool InstancePerEntity => true;

	public override void SetStaticDefaults()
	{
		SetStaticBuffImmunities();
	}

	private static void SetStaticBuffImmunities()
	{
		AddBuffToSpecificImmunitiesOf(ModContent.BuffType<GraniteSurge>(), 483, 482);
		AddBuffToSpecificImmunitiesOf(ModContent.BuffType<Petrify>(), 631);
		AddBuffToSpecificImmunitiesOf(ModContent.BuffType<FungalGrowth>(), 259, 257, 258, 254, 255, 260, 261, 256, 634, 635);
	}

	private static void AddBuffToSpecificImmunitiesOf(int buffType, params int[] NPCTypes)
	{
		foreach (int npcType in NPCTypes)
		{
			Sets.SpecificDebuffImmunity[npcType][buffType] = true;
		}
	}

	public override void PostAI(NPC npc)
	{
		SetDynamicBossBuffImmunities(npc);
	}

	private void SetDynamicBossBuffImmunities(NPC npc)
	{
		if (buffImmunitiesSet)
		{
			return;
		}
		buffImmunitiesSet = true;
		if (!((Entity)npc).active || (!npc.immortal && !npc.IsBossOrRelated()))
		{
			return;
		}
		foreach (int buff in ThoriumCacheHandler.BossBuffImmunity)
		{
			if ((!Sets.SpecificDebuffImmunity[npc.type][buff]) ?? true)
			{
				npc.BecomeImmuneTo(buff);
			}
		}
	}
}
