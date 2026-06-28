using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Thorium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ThoriumShield : ModItem
{
	public static readonly int LifeShieldMax = 16;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { LifeShieldMax });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 35, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 3;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().MetalShieldMax = LifeShieldMax;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ThoriumBar>(), 8);
		obj.AddIngredient(292, 1);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ThoriumAnvil>());
		obj.Register();
	}
}
