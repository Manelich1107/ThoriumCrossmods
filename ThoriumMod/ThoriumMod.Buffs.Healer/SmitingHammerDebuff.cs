using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class SmitingHammerDebuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffSmitingHammer = true;
	}
}
