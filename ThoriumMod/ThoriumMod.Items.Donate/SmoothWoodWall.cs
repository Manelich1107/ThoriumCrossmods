using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Walls;

namespace ThoriumMod.Items.Donate;

public class SmoothWoodWall : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.SmoothWoodWall>());
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleSmoothWood, ((ModItem)this).Type, 4);
		donatorRecipe.AddIngredient(ModContent.ItemType<SmoothWood>(), 1);
		donatorRecipe.AddTile(18);
		donatorRecipe.Register();
	}
}
