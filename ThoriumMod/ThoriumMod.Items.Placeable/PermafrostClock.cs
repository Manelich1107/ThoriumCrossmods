using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class PermafrostClock : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureClock>(), 4);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 3);
		obj.AddIngredient(170, 6);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Misc.Permafrost>(), 10);
		obj.AddTile(106);
		obj.Register();
	}
}
