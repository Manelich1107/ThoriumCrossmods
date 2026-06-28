using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class CrimtaneTomahawk : TomahawkItemBase
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 14;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 10);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CrimtaneTomahawkPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(125);
		obj.AddIngredient(1257, 2);
		obj.AddTile(16);
		obj.Register();
	}
}
