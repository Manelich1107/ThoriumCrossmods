using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Titan;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TitanGreaves : ModItem
{
	public static readonly int MovementSpeed = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 85, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 12;
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TitanicBar>(), 15);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
