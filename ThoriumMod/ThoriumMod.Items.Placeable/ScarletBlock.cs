using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class ScarletBlock : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<ScarletChestPlatform>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(4);
		obj.AddIngredient(133, 1);
		obj.AddIngredient(174, 1);
		obj.AddTile(283);
		obj.AddDecraftCondition(Condition.DownedEowOrBoc);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<ScarletWall>(), 4);
		obj2.AddTile(18);
		obj2.AddDecraftCondition(Condition.DownedEowOrBoc);
		obj2.Register();
		Recipe obj3 = ((ModItem)this).CreateRecipe(1);
		obj3.AddIngredient(ModContent.ItemType<ScarletPlatform>(), 2);
		obj3.AddDecraftCondition(Condition.DownedEowOrBoc);
		obj3.Register();
		Recipe obj4 = ((ModItem)this).CreateRecipe(1);
		obj4.AddIngredient(ModContent.ItemType<StrippedScarletBlock>(), 1);
		obj4.AddTile(106);
		obj4.Register();
	}
}
