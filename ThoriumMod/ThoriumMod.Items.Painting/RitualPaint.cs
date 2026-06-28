using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Painting;

public class RitualPaint : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<PaintTile4x3>(), 2);
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BlankPainting>(), 1);
		obj.AddIngredient(3458, 1);
		obj.AddIngredient(3456, 1);
		obj.AddIngredient(3457, 1);
		obj.AddIngredient(3459, 1);
		obj.AddTile(18);
		obj.Register();
	}
}
