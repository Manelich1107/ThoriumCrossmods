using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

public class Cloth : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
		((ModItem)this).Item.rare = 0;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(150, 4);
		obj.AddTile(18);
		obj.Register();
	}
}
