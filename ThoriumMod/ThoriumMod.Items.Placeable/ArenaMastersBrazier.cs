using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ArenaMastersBrazier : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.ArenaMastersBrazier>(), 0);
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(966, 1);
		obj.AddIngredient(1859, 1);
		obj.AddIngredient(1431, 1);
		obj.AddIngredient(63, 1);
		obj.AddIngredient(1128, 2);
		obj.AddIngredient(1225, 2);
		obj.AddTile(134);
		obj.Register();
	}
}
