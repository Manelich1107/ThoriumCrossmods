using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class PocketFusionGenerator : ThoriumItem
{
	public static readonly int AccDamage = 18;

	public static readonly int DefenseMax = 6;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DefenseMax });

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accPocketFusionGenerator.Set(((ModItem)this).Item);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.togglePocketFusionGenerator, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangeAlienTech>(), 2);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 8);
		donatorRecipe.AddIngredient(175, 8);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
