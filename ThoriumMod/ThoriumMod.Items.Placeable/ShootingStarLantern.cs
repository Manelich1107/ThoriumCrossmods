using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ShootingStarLantern : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureLantern>(), 18);
		((Entity)((ModItem)this).Item).width = 12;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarBrick>(), 6);
		obj.AddIngredient(8, 1);
		obj.AddTile(412);
		obj.Register();
	}
}
