using System.Collections.Generic;
using Terraria;

namespace RagnarokMod.Utils;

internal class GetRecipe
{
	internal Recipe[] Recipes;

	internal int Result;

	internal int Stack;

	public GetRecipe()
	{
		Recipes = Main.recipe;
	}

	public void LookFor(int result, int stack)
	{
		Result = result;
		Stack = stack;
	}

	public List<Recipe> Search()
	{
		List<Recipe> recipelist = new List<Recipe>();
		Recipe[] recipes = Recipes;
		foreach (Recipe recipe in recipes)
		{
			if (recipe.createItem.type == Result)
			{
				recipe.ReplaceResult(recipe.createItem.type, Stack);
				recipelist.Add(recipe);
			}
		}
		return recipelist;
	}
}
