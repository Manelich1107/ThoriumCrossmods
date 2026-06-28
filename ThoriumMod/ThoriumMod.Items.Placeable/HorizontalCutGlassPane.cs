using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class HorizontalCutGlassPane : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.HorizontalCutGlassPane>(), 0);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 16;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GlassPane>(), 1);
		obj.AddTile(283);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<HorizontalCutGlassPaneWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
	}
}
