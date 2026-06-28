using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class SoulForge : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<SoulForgeNew>(), 0);
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.rare = 6;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(524, 1);
		obj.AddIngredient(1225, 8);
		obj.AddIngredient(547, 5);
		obj.AddIngredient(549, 5);
		obj.AddIngredient(548, 5);
		obj.AddTile(134);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(1221, 1);
		obj2.AddIngredient(1225, 8);
		obj2.AddIngredient(547, 5);
		obj2.AddIngredient(549, 5);
		obj2.AddIngredient(548, 5);
		obj2.AddTile(134);
		obj2.Register();
	}
}
