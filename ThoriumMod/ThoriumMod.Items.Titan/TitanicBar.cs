using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Titan;

[LegacyName(new string[] { "TitanBar" })]
public class TitanicBar : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<Bars>(), 7);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 38, 0);
		((ModItem)this).Item.rare = 6;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(2);
		obj.AddIngredient(ModContent.ItemType<ThoriumBar>(), 2);
		obj.AddIngredient(520, 1);
		obj.AddIngredient(521, 1);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
