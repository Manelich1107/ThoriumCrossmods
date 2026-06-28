using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Paralyzed : ModBuff
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.BossBuffImmunity.Add(((ModBuff)this).Type);
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffParalyzed = true;
	}
}
