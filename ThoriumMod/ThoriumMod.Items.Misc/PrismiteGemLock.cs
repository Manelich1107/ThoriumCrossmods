using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class PrismiteGemLock : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<GemLockTile>(), 3);
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(178, 1);
		obj.AddIngredient(999, 1);
		obj.AddIngredient(180, 1);
		obj.AddIngredient(179, 1);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 1);
		obj.AddIngredient(177, 1);
		obj.AddIngredient(181, 1);
		obj.AddIngredient(ModContent.ItemType<Opal>(), 1);
		obj.AddIngredient(182, 1);
		obj.AddIngredient(3, 10);
		obj.AddTile(283);
		obj.Register();
	}
}
