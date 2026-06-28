using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AncientHallowedGuise : HallowedGuise
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddTile(26);
		obj.Register();
	}
}
