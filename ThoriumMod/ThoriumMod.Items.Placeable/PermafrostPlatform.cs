using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class PermafrostPlatform : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 200;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.PermafrostPlatform>(), 0);
		((Entity)((ModItem)this).Item).width = 8;
		((Entity)((ModItem)this).Item).height = 10;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(2);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Misc.Permafrost>(), 1);
		obj.Register();
	}
}
