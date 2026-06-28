using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GelatinousGreaves : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Jelly>(), 10);
		obj.AddIngredient(154, 30);
		obj.AddTile(16);
		obj.Register();
	}
}
