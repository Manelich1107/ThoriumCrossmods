using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Summon;

public class BannerPower : ModBuff
{
	public static readonly int Damage = 25;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { Damage });

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffPowerBanner = true;
	}
}
