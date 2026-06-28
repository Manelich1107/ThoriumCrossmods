using Terraria;

namespace RagnarokMod.Utils;

internal class SimpleRecipeHandler
{
	public void SimpleRecipe(int result, int ing1, int stack1, int ing2, int stack2, int station)
	{
		Recipe.Create(result, 1).AddIngredient(ing1, stack1).AddIngredient(ing2, stack2)
			.AddTile(station)
			.Register();
	}

	public void SimpleRecipe(int result, int ing1, int stack1, int station)
	{
		Recipe.Create(result, 1).AddIngredient(ing1, stack1).AddTile(station)
			.Register();
	}
}
