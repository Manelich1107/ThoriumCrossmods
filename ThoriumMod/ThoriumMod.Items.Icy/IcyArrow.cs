using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Icy;

public class IcyArrow : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 5;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 5);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.IcyArrow>();
		((ModItem)this).Item.shootSpeed = 3.5f;
		((ModItem)this).Item.ammo = AmmoID.Arrow;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(75);
		obj.AddIngredient(40, 75);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
