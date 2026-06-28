using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class BannerPrecision : ModBuff
{
	public static readonly int CritChance = 5;

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffPrecisionBanner = true;
	}
}
