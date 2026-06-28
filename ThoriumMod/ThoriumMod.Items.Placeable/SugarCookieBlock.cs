using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class SugarCookieBlock : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<SugarCookieBlockNew>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(25);
		obj.AddIngredient(1919, 1);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<SugarCookieWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
	}
}
