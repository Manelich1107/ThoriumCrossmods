using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class CosmicFluxStaffHealBuff : ModBuff
{
	public static readonly int BonusHealing = 2;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { BonusHealing });

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.buffCosmicFluxStaffHeal = true;
		thoriumPlayer.healBonus += BonusHealing;
	}
}
