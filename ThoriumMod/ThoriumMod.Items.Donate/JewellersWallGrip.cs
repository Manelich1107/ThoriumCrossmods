using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "JewelersReach" })]
public class JewellersWallGrip : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<JewellersWallGripPro>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 0;
		((ModItem)this).Item.useAnimation = 0;
		((ModItem)this).Item.useTime = 0;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleJewelersWallGrip, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1240, 1);
		donatorRecipe.AddIngredient(1237, 1);
		donatorRecipe.AddIngredient(1239, 1);
		donatorRecipe.AddIngredient(1238, 1);
		donatorRecipe.AddIngredient(1236, 1);
		donatorRecipe.AddIngredient(1241, 1);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
	}
}
