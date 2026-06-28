using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class UnderworldBiomeChest : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<UnderworldChest>(), 0);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(10);
		obj.AddIngredient(ModContent.ItemType<UnderworldBiomeKey>(), 1);
		obj.AddIngredient(48, 10);
		obj.AddTile(16);
		obj.Register();
	}
}
