using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.RangedItems;

public class PhaseDart : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 8);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PhaseDartPro>();
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.ammo = AmmoID.Dart;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(100);
		obj.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 1);
		obj.Register();
	}
}
