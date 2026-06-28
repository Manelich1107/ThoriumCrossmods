using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class TrueArenaMastersBrazier : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.TrueArenaMastersBrazier>(), 0);
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 6;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ArenaMastersBrazier>(), 1);
		obj.AddIngredient(4276, 1);
		obj.AddTile(134);
		obj.Register();
	}
}
