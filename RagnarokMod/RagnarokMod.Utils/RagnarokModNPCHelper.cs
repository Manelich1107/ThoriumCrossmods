using Terraria;

namespace RagnarokMod.Utils;

internal static class RagnarokModNPCHelper
{
	public static bool RagnarokModIsHostile(this NPC npc, object attacker = null, bool ignoreDontTakeDamage = false)
	{
		return !npc.friendly && npc.lifeMax > 5 && npc.chaseable && (!npc.dontTakeDamage || ignoreDontTakeDamage) && !npc.immortal;
	}
}
