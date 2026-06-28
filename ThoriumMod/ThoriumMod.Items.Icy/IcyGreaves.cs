using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Icy;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IcyGreaves : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 3;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 6);
		obj.AddTile(18);
		obj.Register();
	}
}
