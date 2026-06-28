using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.Icy;

[LegacyName(new string[] { "IcyCaltrop" })]
public class IcyTomahawk : TomahawkItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 4);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<IcyTomahawkPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(100);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 2);
		obj.AddTile(18);
		obj.Register();
	}
}
