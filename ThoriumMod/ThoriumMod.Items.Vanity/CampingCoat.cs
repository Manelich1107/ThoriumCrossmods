using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CampingCoat : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(259, 8);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 10);
		obj.AddTile(86);
		obj.Register();
	}
}
