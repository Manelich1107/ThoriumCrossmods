using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class BloodyWandDebuff : ModBuff
{
	public override void Update(NPC npc, ref int buffIndex)
	{
		if (npc.buffTime[buffIndex] <= 5)
		{
			npc.GetThoriumGlobalNPC().bloodyWandStack = 0;
		}
	}
}
