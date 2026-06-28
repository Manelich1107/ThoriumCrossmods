using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "FolvLeggings" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FolvsAncientLeggings : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleFolvsClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 12);
		donatorRecipe.AddIngredient(154, 20);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
