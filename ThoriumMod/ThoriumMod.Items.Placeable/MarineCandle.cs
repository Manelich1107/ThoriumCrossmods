using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class MarineCandle : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureCandle>(), 2);
		((Entity)((ModItem)this).Item).width = 8;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<RefinedMarineBlock>(), 4);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
