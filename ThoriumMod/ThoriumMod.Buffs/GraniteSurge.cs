using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class GraniteSurge : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.LongerExpertDebuff[((ModBuff)this).Type] = true;
		ThoriumCacheHandler.PlayerDoTBuff.Add(((ModBuff)this).Type);
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().debuffGraniteSurge = true;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffGraniteSurge = true;
	}
}
