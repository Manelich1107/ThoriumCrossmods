using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class YewChandelier : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureChandelier>(), 1);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.ArcaneArmor.YewWood>(), 4);
		obj.AddIngredient(8, 4);
		obj.AddIngredient(85, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
