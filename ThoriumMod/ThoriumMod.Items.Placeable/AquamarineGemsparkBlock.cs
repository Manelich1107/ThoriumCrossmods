using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "OnyxGemsparkBlock" })]
public class AquamarineGemsparkBlock : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<AquamarineGemsparkNew>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(20);
		obj.AddIngredient(170, 20);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), 1);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<AquamarineGemsparkWallItem>(), 4);
		obj2.AddTile(18);
		obj2.Register();
		Recipe obj3 = ((ModItem)this).CreateRecipe(1);
		obj3.AddIngredient(ModContent.ItemType<AquamarineGemsparkWallOfflineItem>(), 4);
		obj3.AddTile(18);
		obj3.Register();
	}
}
