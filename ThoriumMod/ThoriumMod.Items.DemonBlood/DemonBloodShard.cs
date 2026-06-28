using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.DemonBlood;

public class DemonBloodShard : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = 8;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ConcentratedThorium>(), 1);
		obj.AddIngredient(521, 1);
		obj.AddIngredient(1332, 1);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
