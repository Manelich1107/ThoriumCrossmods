using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ScarletChest : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.ScarletChest>(), 0);
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 1, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ScarletBlock>(), 8);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 2);
		obj.AddTile(18);
		obj.AddDecraftCondition(Condition.DownedEowOrBoc);
		obj.Register();
	}
}
