using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.Bronze;

[LegacyName(new string[] { "BronzeThrowing" })]
public class BronzeThrowingAxe : ThrowingAxeItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 22;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 15);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BronzeThrowingPro>();
		((ModItem)this).Item.shootSpeed = 5.25f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(100);
		obj.AddIngredient(ModContent.ItemType<BronzeAlloyFragments>(), 2);
		obj.AddTile(16);
		obj.Register();
	}
}
