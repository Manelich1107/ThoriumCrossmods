using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.DemonBlood;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DemonBloodBreastPlate : ModItem
{
	public static readonly float NegateChance = 20f;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { NegateChance });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 24, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		player.aggro += 500;
		player.GetThoriumPlayer().demonBloodBreastplateDodge = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DemonBloodShard>(), 18);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
