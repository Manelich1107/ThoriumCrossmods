using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class RocketFist : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.crit = 6;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item88;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RocketFistPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(175, 10);
		obj.AddIngredient(ModContent.ItemType<SoulofPlight>(), 10);
		obj.AddTile(134);
		obj.Register();
	}
}
