using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.Granite;

public class GraniteThrowingAxe : ThrowingAxeItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 20;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 15);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraniteThrowingAxePro>();
		((ModItem)this).Item.shootSpeed = 5.25f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(100);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 2);
		obj.AddTile(16);
		obj.Register();
	}
}
