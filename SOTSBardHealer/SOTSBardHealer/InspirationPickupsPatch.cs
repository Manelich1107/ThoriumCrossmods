using SOTS.Void;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;

namespace SOTSBardHealer;

public class InspirationPickupsPatch : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		return item.ModItem is InspirationNote;
	}

	public override bool OnPickup(Item item, Player player)
	{
		if (player.GetModPlayer<SecretsOfThoriumPlayer>().HypersonicTuner || player.GetModPlayer<SecretsOfThoriumPlayer>().SubsonicTuner)
		{
			ModItem modItem = item.ModItem;
			InspirationNote note = (InspirationNote)(object)((modItem is InspirationNote) ? modItem : null);
			if (note != null && note.HealInspirationAmount > 0)
			{
				VoidPlayer modPlayer = player.GetModPlayer<VoidPlayer>();
				modPlayer.voidMeter += (float)note.HealInspirationAmount;
				VoidPlayer.VoidEffect(player, note.HealInspirationAmount, false, true);
				return player.GetModPlayer<SecretsOfThoriumPlayer>().SubsonicTuner;
			}
		}
		return true;
	}
}
