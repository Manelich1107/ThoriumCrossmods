using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.ArcaneArmor;

public class YewWood : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 9;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.YewWood>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 10);
		((ModItem)this).Item.rare = 2;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<YewWoodWall>(), 4);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Placeable.YewPlatform>(), 2);
		obj2.Register();
		Recipe obj3 = ((ModItem)this).CreateRecipe(1);
		obj3.AddIngredient(ModContent.ItemType<YewWoodFence>(), 4);
		obj3.AddTile(18);
		obj3.Register();
		Recipe obj4 = ((ModItem)this).CreateRecipe(1);
		obj4.AddIngredient(ModContent.ItemType<CarvedYewWoodBlock>(), 1);
		obj4.AddTile(106);
		obj4.Register();
	}
}
