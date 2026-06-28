using Terraria;

namespace RagnarokMod.Utils;

internal class RecipeHelper
{
	internal Recipe Result;

	public RecipeHelper(Recipe recipe)
	{
		Result = recipe;
	}

	public void Remove(int IngredientType)
	{
		Result.RemoveIngredient(IngredientType);
	}

	public void Add(int IngredientType, int amount)
	{
		Result.AddIngredient(IngredientType, amount);
	}

	public void Disable()
	{
		Result.DisableRecipe();
	}
}
