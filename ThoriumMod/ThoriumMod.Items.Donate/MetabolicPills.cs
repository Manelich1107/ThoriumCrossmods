using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MetabolicPills : ThoriumItem
{
	public static readonly int DurationDecrease = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DurationDecrease });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accMetabolicPills = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleMetabolicPills, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(535, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<PotionChaser>(), 1);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
	}
}
