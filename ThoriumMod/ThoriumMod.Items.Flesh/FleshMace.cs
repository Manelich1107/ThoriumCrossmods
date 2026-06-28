using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Flesh;

public class FleshMace : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 45;
		((ModItem)this).Item.knockBack = 6f;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FleshMacePro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<UnfathomableFlesh>(), 9);
		obj.AddTile(134);
		obj.Register();
	}
}
