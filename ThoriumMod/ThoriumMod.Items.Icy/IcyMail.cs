using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Icy;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IcyMail : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 7, 50);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 8);
		obj.AddTile(18);
		obj.Register();
	}
}
