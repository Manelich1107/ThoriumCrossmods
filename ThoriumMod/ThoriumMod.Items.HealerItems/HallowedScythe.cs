using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class HallowedScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 38;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 54;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 60, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HallowedScythePro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddTile(134);
		obj.Register();
	}
}
