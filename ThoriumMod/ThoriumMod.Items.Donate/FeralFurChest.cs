using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "FeralSkinChest" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FeralFurChest : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.vanity = true;
	}
}
