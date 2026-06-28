using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ScarletClock : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureClock>(), 6);
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 3);
		obj.AddIngredient(170, 6);
		obj.AddIngredient(ModContent.ItemType<ScarletBlock>(), 10);
		obj.AddTile(106);
		obj.Register();
	}
}
