using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Common.GlobalItems;

public class BardApplyOnUse : GlobalItem
{
	public override bool? UseItem(Item item, Player player)
	{
		RagnarokModPlayer ragPlayer = player.GetModPlayer<RagnarokModPlayer>();
		if (MiscHelper.MatchBardItem(item, (BardInstrumentType)3) && ragPlayer.sirenScale)
		{
			ragPlayer.stringInstrumentUsed = true;
			ragPlayer.EnsureMiniAnahita();
		}
		return ((GlobalItem)this).UseItem(item, player);
	}
}
