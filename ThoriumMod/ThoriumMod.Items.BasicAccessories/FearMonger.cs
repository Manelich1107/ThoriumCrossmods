using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

public class FearMonger : ModItem
{
	public static readonly int DamageReduction = 6;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DamageReduction });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.aggro -= 400;
		player.GetThoriumPlayer().thoriumEndurance += (float)DamageReduction / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3015, 1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddTile(114);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(3016, 1);
		obj2.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj2.AddTile(114);
		obj2.Register();
	}
}
