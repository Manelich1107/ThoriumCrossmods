using SpiritMod.NPCs;
using Terraria;
using Terraria.ModLoader;

namespace SpiritBardHealer.Buffs;

public class SummonTag15 : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = false;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetGlobalNPC<GNPC>().summonTag = 15;
	}
}
