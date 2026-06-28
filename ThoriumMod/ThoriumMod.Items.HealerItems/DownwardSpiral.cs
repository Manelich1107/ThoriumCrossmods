using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "DarkScythe" })]
public class DownwardSpiral : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 11;
		scytheSoulCharge = 1;
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 27, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DownwardSpiralPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(57, 8);
		obj.AddTile(16);
		obj.Register();
	}
}
