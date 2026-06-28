using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Flesh;

public class UnfathomableFlesh : ModItem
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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(3);
		obj.AddIngredient(1329, 3);
		obj.AddIngredient(1332, 1);
		obj.AddIngredient(521, 1);
		obj.AddTile(134);
		obj.Register();
	}
}
