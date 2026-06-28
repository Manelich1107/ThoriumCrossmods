using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.BardItems.Percussion;

public class BardMeleeHitPlayer : ModPlayer
{
	public override void OnHitNPCWithItem(Item item, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (item.type == ModContent.ItemType<DrumStick>() && item.ModItem is DrumStick drum)
		{
			drum.TriggerMeleeHit(((ModPlayer)this).Player, target, hit, damageDone);
		}
	}
}
