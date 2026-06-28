using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Icy;

public class IceBreaker : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3835);
		((ModItem)this).Item.damage = 5;
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<IceBreakerPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 8);
		obj.AddTile(18);
		obj.Register();
	}
}
