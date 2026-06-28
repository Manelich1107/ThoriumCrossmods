using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Icy;

[LegacyName(new string[] { "SnowBall" })]
public class TheSnowball : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 8;
		((ModItem)this).Item.knockBack = 4.5f;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheSnowballPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 8);
		obj.AddTile(18);
		obj.Register();
	}
}
