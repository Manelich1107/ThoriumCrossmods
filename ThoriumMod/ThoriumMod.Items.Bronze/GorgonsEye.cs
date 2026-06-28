using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Bronze;

public class GorgonsEye : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GorgonsEyePro>();
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.damage = 24;
		((ModItem)this).Item.knockBack = 2f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BronzeAlloyFragments>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
