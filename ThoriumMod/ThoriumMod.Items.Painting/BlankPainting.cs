using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;

namespace ThoriumMod.Items.Painting;

public class BlankPainting : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 0);
		((ModItem)this).Item.rare = 0;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(9, 10);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 4);
		obj.AddTile(18);
		obj.Register();
	}
}
