using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class GoldDumboOctopusCage : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.GoldDumboOctopusCage>(), 0);
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2208, 1);
		obj.AddIngredient(ModContent.ItemType<GoldDumboOctopus>(), 1);
		obj.Register();
	}
}
