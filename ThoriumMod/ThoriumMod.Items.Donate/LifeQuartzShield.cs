using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LifeQuartzShield : ThoriumItem
{
	public static readonly int LifeThreshold = 25;

	public static readonly int DamageReduction = 10;

	public static readonly int Cooldown = 30;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { LifeThreshold, DamageReduction, Cooldown });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.lifeRegenTime += 5f;
		player.GetThoriumPlayer().accLifeQuartzShield = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleLifeQuartzShield, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<LifeQuartz>(), 6);
		donatorRecipe.AddIngredient(178, 1);
		donatorRecipe.AddIngredient(177, 1);
		donatorRecipe.AddIngredient(181, 1);
		donatorRecipe.AddIngredient(4412, 1);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
