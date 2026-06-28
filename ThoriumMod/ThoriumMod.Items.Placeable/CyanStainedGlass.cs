using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Walls;

namespace ThoriumMod.Items.Placeable;

public class CyanStainedGlass : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.CyanStainedGlass>());
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 50);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(20);
		obj.AddIngredient(392, 20);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
