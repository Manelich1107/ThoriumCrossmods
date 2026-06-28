using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.RangedItems;

public class TalonArrow : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 4;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 10);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TalonArrowPro>();
		((ModItem)this).Item.shootSpeed = 3f;
		((ModItem)this).Item.ammo = AmmoID.Arrow;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(50);
		obj.AddIngredient(40, 50);
		obj.AddIngredient(ModContent.ItemType<Talon>(), 1);
		obj.AddTile(16);
		obj.Register();
	}
}
