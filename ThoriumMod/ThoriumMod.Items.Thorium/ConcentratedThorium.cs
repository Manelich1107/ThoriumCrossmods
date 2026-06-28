using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Thorium;

public class ConcentratedThorium : ModItem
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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 14, 0);
		((ModItem)this).Item.rare = 8;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(5);
		obj.AddIngredient(ModContent.ItemType<ThoriumBar>(), 1);
		obj.AddIngredient(1508, 1);
		obj.AddTile(134);
		obj.Register();
	}
}
