using CalamityMod;
using RagnarokMod.Riffs;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RagnarokMod.Items;

public class RiffTester : BardItem
{
	public override string Texture => "RagnarokMod/Items/BardItems/Consumable/InspirationEssence";

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 11;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.noMelee = true;
	}

	public override bool? BardUseItem(Player player)
	{
		if (CalamityUtils.Calamity(player).cooldowns.TryGetValue(RiffLoader.RiffCooldown.ID, out var cooldown))
		{
			cooldown.timeLeft = 0;
		}
		return true;
	}
}
