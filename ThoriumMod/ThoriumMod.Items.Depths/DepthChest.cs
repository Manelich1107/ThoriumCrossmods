using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Depths;

public class DepthChest : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<DepthChestTile>(), 0);
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Placeable.RefinedMarineBlock>(), 8);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 2);
		obj.AddTile(18);
		obj.Register();
	}
}
