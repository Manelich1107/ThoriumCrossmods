using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VampireHunterBoots : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
		((ModItem)this).Item.vanity = true;
	}
}
