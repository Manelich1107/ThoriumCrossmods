using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Slowed : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		ThoriumCacheHandler.BossBuffImmunity.Add(((ModBuff)this).Type);
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffSlowed = true;
	}
}
