using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class MixTape : BardItem
{
	public static readonly int AccDamage = 25;

	public override void SetBardDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 25, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accMixtape = true;
	}
}
