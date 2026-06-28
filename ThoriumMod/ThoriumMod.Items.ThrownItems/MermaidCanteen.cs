using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MermaidCanteen : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().throwerExhaustionMax += 720;
		player.GetThoriumPlayer().canteenCadet = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Canteen>(), 1);
		obj.AddIngredient(ModContent.ItemType<AbyssalChitin>(), 10);
		obj.AddTile(114);
		obj.Register();
	}
}
