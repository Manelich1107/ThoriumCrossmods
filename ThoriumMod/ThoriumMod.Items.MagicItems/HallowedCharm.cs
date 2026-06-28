using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.MagicItems;

public class HallowedCharm : ModItem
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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(3);
		obj.AddIngredient(501, 3);
		obj.AddIngredient(520, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
