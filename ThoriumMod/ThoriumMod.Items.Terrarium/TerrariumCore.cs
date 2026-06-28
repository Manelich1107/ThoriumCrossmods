using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumCore : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(2);
		obj.AddRecipeGroup(ThoriumRecipes.AnyCopperBarGroup, 1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 1);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyDemoniteBarGroup, 1);
		obj.AddIngredient(117, 1);
		obj.AddIngredient(175, 1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyCobaltBarGroup, 1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyMythrilBarGroup, 1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyAdamantiteBarGroup, 1);
		obj.AddIngredient(1225, 1);
		obj.AddIngredient(1006, 1);
		obj.AddIngredient(1508, 1);
		obj.AddTile(412);
		obj.Register();
	}
}
