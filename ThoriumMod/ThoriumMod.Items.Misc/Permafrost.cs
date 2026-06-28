using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class Permafrost : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.Permafrost>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<PermafrostWall>(), 4);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Placeable.PermafrostPlatform>(), 2);
		obj2.Register();
	}
}
