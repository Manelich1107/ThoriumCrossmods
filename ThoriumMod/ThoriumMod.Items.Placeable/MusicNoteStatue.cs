using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class MusicNoteStatue : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<Statues>(), 3);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3, 50);
		obj.AddIngredient(ModContent.ItemType<InspirationFragment>(), 1);
		obj.AddIngredient(ModContent.ItemType<ThoriumBar>(), 5);
		obj.AddTile(283);
		obj.Register();
	}
}
