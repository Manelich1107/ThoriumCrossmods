using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LightAutomatonNuvaArmor : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Guck";

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(19, 15);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddIngredient(520, 3);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(706, 15);
		obj2.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj2.AddIngredient(520, 3);
		obj2.AddTile(18);
		obj2.Register();
	}
}
