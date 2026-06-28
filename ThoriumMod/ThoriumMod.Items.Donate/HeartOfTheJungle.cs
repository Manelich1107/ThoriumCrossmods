using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HeartOfTheJungle : ThoriumItem
{
	public static readonly int AccDamage = 40;

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.rare = DonatorRarity.Get(-12);
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accHeartOfTheJungle.Set(((ModItem)this).Item);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleHeartOfTheJungle, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3336, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<EyeoftheStorm>(), 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
