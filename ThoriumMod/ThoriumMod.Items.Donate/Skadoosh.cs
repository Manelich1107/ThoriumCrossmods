using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class Skadoosh : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SkadooshPro>();
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.damage = 150;
		((ModItem)this).Item.knockBack = 6f;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSkadoosh, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(520, 10);
		donatorRecipe.AddIngredient(528, 1);
		donatorRecipe.AddIngredient(3458, 12);
		donatorRecipe.AddIngredient(527, 1);
		donatorRecipe.AddIngredient(521, 10);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
