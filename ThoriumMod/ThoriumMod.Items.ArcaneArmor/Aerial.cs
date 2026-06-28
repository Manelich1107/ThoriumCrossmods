using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.ArcaneArmor;

public class Aerial : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AerialPro>();
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.damage = 16;
		((ModItem)this).Item.knockBack = 4f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(320, 7);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
