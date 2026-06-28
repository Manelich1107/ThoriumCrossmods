using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class WhiteDwarfDye : ModItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 50, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(126, 1);
		obj.AddIngredient(ModContent.ItemType<WhiteDwarfFragment>(), 10);
		obj.AddTile(228);
		obj.Register();
	}
}
