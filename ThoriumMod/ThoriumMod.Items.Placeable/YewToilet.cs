using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class YewToilet : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureToilet>(), 1);
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.ArcaneArmor.YewWood>(), 6);
		obj.AddTile(106);
		obj.Register();
	}
}
