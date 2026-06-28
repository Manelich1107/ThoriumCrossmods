using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ShootingStarBed : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureBed>(), 18);
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarBrick>(), 15);
		obj.AddIngredient(225, 5);
		obj.AddTile(412);
		obj.Register();
	}
}
