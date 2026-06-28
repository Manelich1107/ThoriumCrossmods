using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Walls;

namespace ThoriumMod.Items.Placeable;

public class BloodstainedWall : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.BloodstainedWall>());
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(4);
		obj.AddIngredient(ModContent.ItemType<BloodstainedBlock>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
