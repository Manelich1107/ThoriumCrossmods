using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CausticLeggings : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Cescade";

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 18;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 15);
		obj.AddIngredient(19, 5);
		obj.AddTile(86);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(225, 15);
		obj2.AddIngredient(706, 5);
		obj2.AddTile(86);
		obj2.Register();
	}
}
