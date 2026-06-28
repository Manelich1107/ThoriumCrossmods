using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Freezing : ModBuff
{
	public override void SetStaticDefaults()
	{
		Sets.GrantImmunityWith[((ModBuff)this).Type] = new List<int> { 44 };
		ThoriumCacheHandler.BossBuffImmunity.Add(((ModBuff)this).Type);
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffFreezing = true;
	}
}
