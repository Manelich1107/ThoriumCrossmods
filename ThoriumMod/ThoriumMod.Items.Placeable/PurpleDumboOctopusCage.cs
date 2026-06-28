using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class PurpleDumboOctopusCage : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.PurpleDumboOctopusCage>(), 0);
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 32;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2208, 1);
		obj.AddIngredient(ModContent.ItemType<PurpleDumboOctopus>(), 1);
		obj.Register();
	}
}
