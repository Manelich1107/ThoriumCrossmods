using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class FallingChandelier : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DisableAutomaticPlaceableDrop[((ModItem)this).Type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.FallingChandelier>(), 0);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(10);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 4);
		obj.AddIngredient(8, 4);
		obj.AddIngredient(502, 1);
		obj.AddTile(134);
		obj.Register();
	}
}
