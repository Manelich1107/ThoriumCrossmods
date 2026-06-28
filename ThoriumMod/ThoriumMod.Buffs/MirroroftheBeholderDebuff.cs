using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class MirroroftheBeholderDebuff : ModBuff
{
	public static readonly int EnemyDamageTakenIncrease = 15;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { EnemyDamageTakenIncrease });

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffMirroroftheBeholder = true;
	}
}
