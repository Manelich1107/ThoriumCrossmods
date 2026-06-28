using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class PlateBrick : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<PlateBrickTile>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(15);
		obj.AddIngredient(3, 5);
		obj.AddIngredient(ModContent.ItemType<StrangePlating>(), 1);
		obj.AddTile(17);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<PlateBrickWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
		Recipe obj3 = ((ModItem)this).CreateRecipe(1);
		obj3.AddIngredient(ModContent.ItemType<PlatePlatform>(), 2);
		obj3.Register();
	}
}
