using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "ThoriumChalice" })]
public class ThoriumCup : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureCup>(), 0);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 4);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ThoriumBlock>(), 2);
		obj.AddTile(18);
		obj.Register();
	}
}
