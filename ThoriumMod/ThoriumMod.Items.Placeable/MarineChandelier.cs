using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class MarineChandelier : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureChandelier>(), 2);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<RefinedMarineBlock>(), 4);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), 4);
		obj.AddIngredient(85, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
