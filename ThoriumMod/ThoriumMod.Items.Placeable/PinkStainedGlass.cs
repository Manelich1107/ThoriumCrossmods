using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Walls;

namespace ThoriumMod.Items.Placeable;

public class PinkStainedGlass : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.PinkStainedGlass>());
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 45);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(20);
		obj.AddIngredient(392, 20);
		obj.AddIngredient(ModContent.ItemType<Opal>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
