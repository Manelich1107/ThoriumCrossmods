using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class CelestialBrick : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.CelestialBrick>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(10);
		obj.AddIngredient(3, 10);
		obj.AddIngredient(ModContent.ItemType<CelestialFragment>(), 1);
		obj.AddTile(412);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<CelestialBrickWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
		Recipe obj3 = ((ModItem)this).CreateRecipe(1);
		obj3.AddIngredient(ModContent.ItemType<CelestialPlatform>(), 2);
		obj3.Register();
	}
}
