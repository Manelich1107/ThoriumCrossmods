using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class MeteoriteClusterBomb : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((ModItem)this).Item.damage = 16;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 3);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MeteoriteClusterBombPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(125);
		obj.AddIngredient(117, 2);
		obj.AddTile(16);
		obj.Register();
	}
}
