using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class LustrousBaton : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 26;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 66;
		((Entity)((ModItem)this).Item).height = 66;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LustrousBatonPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(409, 35);
		obj.AddIngredient(502, 10);
		obj.AddIngredient(521, 5);
		obj.AddTile(134);
		obj.Register();
	}
}
