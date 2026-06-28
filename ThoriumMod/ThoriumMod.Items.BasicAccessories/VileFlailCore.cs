using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[LegacyName(new string[] { "VileCore" })]
public class VileFlailCore : ThoriumItem
{
	public static readonly int AccDamage = 65;

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 35, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accVileFlailCore = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IronFlailCore>(), 1);
		obj.AddIngredient(1332, 25);
		obj.AddTile(134);
		obj.Register();
	}
}
