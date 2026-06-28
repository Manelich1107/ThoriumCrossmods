using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "BaconRecipe" })]
public class TheAlmightyRecipe : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = -11;
	}
}
