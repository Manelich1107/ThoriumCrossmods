using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "RecipeCatalog" })]
public class GuidesFinalGift : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<GuidesFinalGiftTile>(), 0);
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleGuidesFinalGift, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(267, 1);
		donatorRecipe.AddIngredient(3467, 5);
		donatorRecipe.AddIngredient(3459, 6);
		donatorRecipe.AddIngredient(3456, 6);
		donatorRecipe.AddIngredient(3457, 6);
		donatorRecipe.AddIngredient(3458, 6);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
