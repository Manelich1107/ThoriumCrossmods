using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

public class SmoothWood : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.SmoothWood>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleSmoothWood, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(9, 1);
		donatorRecipe.AddTile(106);
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleSmoothWood, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(ModContent.ItemType<SmoothWoodWall>(), 4);
		donatorRecipe2.AddTile(18);
		donatorRecipe2.Register();
	}
}
