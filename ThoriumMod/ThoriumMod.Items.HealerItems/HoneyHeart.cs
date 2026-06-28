using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "SweetHeart" })]
public class HoneyHeart : ThoriumItem
{
	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().honeyHeart = true;
	}
}
