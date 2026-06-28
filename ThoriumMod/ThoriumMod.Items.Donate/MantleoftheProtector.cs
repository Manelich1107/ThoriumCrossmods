using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "MantleProtector" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MantleoftheProtector : ThoriumItem
{
	public static readonly int DebuffDispelTimer = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DebuffDispelTimer });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.defense = 4;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.longInvince = true;
		player.GetThoriumPlayer().accMantleoftheProtector = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleMantleoftheProtector, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 8);
		donatorRecipe.AddIngredient(554, 1);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
	}
}
