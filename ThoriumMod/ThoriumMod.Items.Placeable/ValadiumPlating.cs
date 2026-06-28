using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Valadium;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ValadiumPlating : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.ValadiumPlating>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3, 1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Valadium.ValadiumChunk>(), 1);
		obj.AddTile(283);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<ValadiumPlatingWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
		Recipe obj3 = ((ModItem)this).CreateRecipe(1);
		obj3.AddIngredient(ModContent.ItemType<ValadiumPlatform>(), 2);
		obj3.Register();
	}
}
