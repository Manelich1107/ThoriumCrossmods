using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Steel;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BlacksmithsBarrier : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 15, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accReducedKnockback = true;
	}
}
