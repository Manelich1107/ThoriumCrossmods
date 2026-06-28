using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class AquamarineStoneBlock : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DisableAutomaticPlaceableDrop[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.Aquamarine>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddCondition(Condition.InGraveyard);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), 1);
		obj.AddIngredient(3, 1);
		obj.AddTile(283);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<AquamarineStoneWall>(), 4);
		obj2.AddTile(18);
		obj2.Register();
	}
}
