using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumMod.Items.HealerItems;

public class BoneBaton : ScytheItem
{
	public override void SetStaticDefaults()
	{
		SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		SetDefaultsToScythe();
		((ModItem)this).Item.damage = 28;
		scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 70;
		((Entity)((ModItem)this).Item).height = 78;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BoneBatonPro>();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(154, 30);
		obj.AddIngredient(ModContent.ItemType<SoulofPlight>(), 10);
		obj.AddTile(134);
		obj.Register();
	}
}
