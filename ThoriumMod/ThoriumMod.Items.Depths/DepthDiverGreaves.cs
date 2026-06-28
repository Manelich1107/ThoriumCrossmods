using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Depths;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DepthDiverGreaves : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 7;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 14);
		obj.AddTile(16);
		obj.Register();
	}
}
