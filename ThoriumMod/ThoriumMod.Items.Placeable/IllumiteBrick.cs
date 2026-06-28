using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Illumite;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class IllumiteBrick : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.IllumiteBrick>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(5);
		obj.AddIngredient(3, 5);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Illumite.IllumiteChunk>(), 1);
		obj.AddTile(17);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<IllumiteBrickWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
	}
}
