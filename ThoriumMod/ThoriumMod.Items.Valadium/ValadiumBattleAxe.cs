using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.Valadium;

public class ValadiumBattleAxe : ThrowingAxeItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 38;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 40);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ValadiumBattleAxePro>();
		((ModItem)this).Item.shootSpeed = 6.5f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(125);
		obj.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 2);
		obj.AddTile(134);
		obj.Register();
	}
}
