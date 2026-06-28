using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class BannerDamage : ModBuff
{
	public static readonly int Damage = 10;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { 10 });

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffCombatBanner = true;
	}
}
