using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "ScaleBlock" })]
public class AquaiteScaleBlock : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<AquaiteScaleBlockTile>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(10);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Depths.Aquaite>(), 1);
		obj.AddIngredient(ModContent.ItemType<DepthScale>(), 2);
		obj.AddTile(17);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<AquaiteScaleWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
	}
}
