using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class ChlorophyteTomahawk : TomahawkItemBase
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 60);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ChlorophyteTomahawkPro>();
		((ModItem)this).Item.shootSpeed = 7.5f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(125);
		obj.AddIngredient(1006, 2);
		obj.AddTile(134);
		obj.Register();
	}
}
