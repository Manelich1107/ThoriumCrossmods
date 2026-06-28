using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CopperBuckler : ModItem
{
	public static readonly int LifeShieldMax = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { LifeShieldMax });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 1;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().MetalShieldMax = LifeShieldMax;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(20, 10);
		obj.AddTile(16);
		obj.Register();
	}
}
