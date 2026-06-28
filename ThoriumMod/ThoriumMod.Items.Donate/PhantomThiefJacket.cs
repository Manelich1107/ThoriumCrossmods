using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PhantomThiefJacket : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.togglePhantomThiefClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 12);
		donatorRecipe.AddIngredient(175, 7);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
