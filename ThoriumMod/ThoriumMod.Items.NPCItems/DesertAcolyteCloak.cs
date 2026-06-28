using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DesertAcolyteCloak : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.vanity = true;
	}
}
