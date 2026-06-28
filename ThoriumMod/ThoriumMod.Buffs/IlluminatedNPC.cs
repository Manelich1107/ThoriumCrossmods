using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class IlluminatedNPC : ModBuff
{
	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffIlluminated = true;
	}
}
