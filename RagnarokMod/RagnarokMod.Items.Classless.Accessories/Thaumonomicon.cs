using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Classless.Accessories;

public class Thaumonomicon : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<RagnarokModPlayer>().HasThaumonomicon = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(149, 1).AddIngredient(502, 3)
			.AddTile(101)
			.Register();
	}
}
