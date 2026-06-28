using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NightDragonMask : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleNightDragonClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 10);
		donatorRecipe.AddIngredient(521, 2);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
