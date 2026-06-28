using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BlueKnightGreaves : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.vanity = true;
	}
}
