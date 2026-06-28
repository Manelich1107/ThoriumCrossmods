using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class HeartRateMonitor : ThoriumItem
{
	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateInfoAccessory(Player player)
	{
		player.GetThoriumPlayer().healsPerSecondToggle = true;
	}
}
