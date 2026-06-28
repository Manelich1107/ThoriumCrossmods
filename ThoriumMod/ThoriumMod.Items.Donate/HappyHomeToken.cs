using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "HomeToken" })]
public class HappyHomeToken : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<HappyHomeTokenTile>(), 0);
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleHappyHomeToken, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(RecipeGroupID.Wood, 20);
		donatorRecipe.AddIngredient(520, 1);
		donatorRecipe.AddIngredient(521, 1);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
