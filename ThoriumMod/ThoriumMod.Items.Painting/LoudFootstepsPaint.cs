using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.RangedItems;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Painting;

public class LoudFootstepsPaint : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<PaintTile6x4>(), 5);
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BlankPainting>(), 1);
		obj.AddIngredient(ModContent.ItemType<ElephantGun>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
