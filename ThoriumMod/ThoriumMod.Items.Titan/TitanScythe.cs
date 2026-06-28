using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Titan;

public class TitanScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.crit = 6;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 75, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TitanScythePro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TitanicBar>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
