using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Geode;

[LegacyName(new string[] { "DazzleArrow" })]
public class CrystalArrow : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CrystalArrowPro>();
		((ModItem)this).Item.shootSpeed = 4f;
		((ModItem)this).Item.ammo = AmmoID.Arrow;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(75);
		obj.AddIngredient(40, 75);
		obj.AddIngredient(ModContent.ItemType<CrystalGeode>(), 1);
		obj.AddTile(16);
		obj.Register();
	}
}
