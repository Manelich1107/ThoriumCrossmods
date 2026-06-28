using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class HolyGlare : ModBuff
{
	public static readonly int EnemyDamageTakenIncrease = 15;

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffHolyGlare = true;
	}
}
