using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class BloodstainlessSlab : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.BloodstainlessSlab>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BloodstainedSlab>(), 1);
		obj.AddCondition(Condition.InGraveyard);
		obj.AddCondition(Condition.NearWater);
		obj.Register();
	}
}
