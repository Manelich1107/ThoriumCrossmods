using CalamityMod.Items;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.SummonerItems.Accessories;

public class SquirrelScarf : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityWhiteBuyPrice;
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.maxTurrets++;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(27, 5);
		recipe.AddIngredient(225, 5);
		recipe.AddTile(18);
		recipe.Register();
	}
}
