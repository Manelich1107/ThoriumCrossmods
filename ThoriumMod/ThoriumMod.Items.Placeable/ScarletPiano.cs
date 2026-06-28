using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ScarletPiano : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurniturePiano>(), 6);
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(154, 4);
		obj.AddIngredient(ModContent.ItemType<ScarletBlock>(), 15);
		obj.AddIngredient(149, 1);
		obj.AddTile(106);
		obj.Register();
	}
}
