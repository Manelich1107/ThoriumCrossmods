using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.DD;

[LegacyName(new string[] { "GrogBlueprint" })]
public class BrewBlueprint : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = -11;
	}
}
