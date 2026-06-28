using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.MeleeItems;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GardenersSheath : SwordSheathBase
{
	public override SheathData SheathData => SheathDataLoader.Get<GardenersSheathData>();

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(new object[2]
	{
		DamageMultiplierToString(),
		CooldownToString()
	});

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleGardenersSheath, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<LeatherSheath>(), 1);
		donatorRecipe.AddIngredient(1508, 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<Petal>(), 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
