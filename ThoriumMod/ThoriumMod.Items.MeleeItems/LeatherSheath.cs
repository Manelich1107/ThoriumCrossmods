using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;

namespace ThoriumMod.Items.MeleeItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LeatherSheath : SwordSheathBase
{
	public override SheathData SheathData => SheathDataLoader.Get<LeatherSheathData>();

	public override bool UsesDefaultTooltip => true;

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(259, 3);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 4);
		obj.AddTile(16);
		obj.Register();
	}
}
