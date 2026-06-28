using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class DesertBiomeChest : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.DesertBiomeChest>(), 0);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 0);
		((ModItem)this).Item.rare = -1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(10);
		obj.AddIngredient(ModContent.ItemType<DesertBiomeKey>(), 1);
		obj.AddIngredient(48, 10);
		obj.AddTile(16);
		obj.Register();
	}
}
