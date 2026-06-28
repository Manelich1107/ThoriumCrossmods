using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class PlatePlatform : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 200;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.PlatePlatform>(), 0);
		((Entity)((ModItem)this).Item).width = 8;
		((Entity)((ModItem)this).Item).height = 10;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(2);
		obj.AddIngredient(ModContent.ItemType<PlateBrick>(), 1);
		obj.Register();
	}
}
