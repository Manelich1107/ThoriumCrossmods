using CalamityMod;
using RagnarokMod.Riffs;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.TestingOnly;

public class CantStopWontStop : BardItem
{
	public override string Texture => "RagnarokMod/Items/BardItems/Consumable/InspirationSingularity";

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool isvis)
	{
		PlayerHelper.GetThoriumPlayer(player).bardResource = PlayerHelper.GetThoriumPlayer(player).bardResourceMax;
		if (CalamityUtils.Calamity(player).cooldowns.TryGetValue(RiffLoader.RiffCooldown.ID, out var cooldown))
		{
			cooldown.timeLeft = 0;
		}
	}
}
