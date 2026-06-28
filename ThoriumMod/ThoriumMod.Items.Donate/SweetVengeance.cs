using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SweetVengeance : ThoriumItem
{
	public static readonly int BeeDamage = 30;

	public override void SetDefaults()
	{
		accDamage = $"{BeeDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.panic = true;
		player.longInvince = true;
		player.starCloakItem = ((ModItem)this).Item;
		player.starCloakItem_starVeilOverrideItem = ((ModItem)this).Item;
		player.GetThoriumPlayer().sweetVengeanceItem.Set(((ModItem)this).Item);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleSweetVengeance, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1247, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<SacredHeart>(), 1);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleSweetVengeance, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(862, 1);
		donatorRecipe2.AddIngredient(1578, 1);
		donatorRecipe2.AddTile(114);
		donatorRecipe2.Register();
	}
}
