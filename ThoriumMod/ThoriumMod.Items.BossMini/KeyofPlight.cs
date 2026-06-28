using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.BossMini;

[LegacyName(new string[] { "KeyofFire" })]
public class KeyofPlight : ModItem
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
		obj.AddIngredient(ModContent.ItemType<SoulofPlight>(), 15);
		obj.AddTile(18);
		obj.Register();
	}
}
