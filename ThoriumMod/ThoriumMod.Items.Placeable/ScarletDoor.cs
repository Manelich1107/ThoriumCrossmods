using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ScarletDoor : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<FurnitureDoorClosed>(), 6);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ScarletBlock>(), 6);
		obj.AddTile(18);
		obj.Register();
	}
}
