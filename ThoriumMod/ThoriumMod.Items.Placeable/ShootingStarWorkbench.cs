using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ShootingStarWorkbench : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureWorkbench>(), 18);
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarBrick>(), 10);
		obj.AddTile(412);
		obj.Register();
	}
}
