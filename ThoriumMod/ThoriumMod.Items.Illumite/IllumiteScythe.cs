using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Illumite;

public class IllumiteScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.crit = 4;
		((ModItem)this).Item.damage = 52;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 50, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<IllumiteScythePro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IllumiteIngot>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
