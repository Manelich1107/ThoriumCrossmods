using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.MeleeItems;

public class Nocturnal : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<NocturnalPro>();
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 8, 0);
		((ModItem)this).Item.damage = 28;
		((ModItem)this).Item.knockBack = 4f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3279, 1);
		obj.AddIngredient(3281, 1);
		obj.AddIngredient(3317, 1);
		obj.AddIngredient(3282, 1);
		obj.AddTile(26);
		obj.Register();
	}
}
