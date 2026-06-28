using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AbyssWalkerBoots : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleAbyssalWalkerClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 10);
		donatorRecipe.AddRecipeGroup(RecipeGroupID.IronBar, 10);
		donatorRecipe.AddTile(18);
		donatorRecipe.Register();
	}
}
