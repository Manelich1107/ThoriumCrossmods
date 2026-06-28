using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Steel;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SteelChestplate : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 6;
	}
}
