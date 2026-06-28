using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Corrosion : ModBuff
{
	public override void SetStaticDefaults()
	{
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffCorrosion = true;
	}
}
