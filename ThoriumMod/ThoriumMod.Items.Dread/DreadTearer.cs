using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Dread;

public class DreadTearer : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 54;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 75, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DreadTearerPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DreadSoul>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
