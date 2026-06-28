using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossMini;

public class KeyofFungus : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 0;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(183, 35);
		obj.AddIngredient(520, 5);
		obj.AddIngredient(521, 5);
		obj.AddTile(18);
		obj.Register();
	}
}
