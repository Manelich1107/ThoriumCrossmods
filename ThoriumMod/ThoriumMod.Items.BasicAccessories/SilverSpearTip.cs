using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

public class SilverSpearTip : ThoriumItem
{
	public static readonly int AccDamage = 50;

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
		accessoryType = AccessoryType.SpearTip;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().spearNormal = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 12);
		obj.AddTile(16);
		obj.Register();
	}
}
