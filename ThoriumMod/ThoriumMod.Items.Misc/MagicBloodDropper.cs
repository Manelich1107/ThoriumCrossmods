using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class MagicBloodDropper : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<BloodDropTile>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 40);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(3);
		obj.AddIngredient(3186, 3);
		obj.AddIngredient(ModContent.ItemType<Blood>(), 1);
		obj.AddTile(125);
		obj.Register();
	}
}
