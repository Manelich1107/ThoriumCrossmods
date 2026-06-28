using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BloodAstronautSuit : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleBloodAstronautClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(2860, 25);
		donatorRecipe.AddIngredient(ModContent.ItemType<Blood>(), 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
