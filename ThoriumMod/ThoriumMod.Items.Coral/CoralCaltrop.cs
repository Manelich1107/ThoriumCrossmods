using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.Coral;

[LegacyName(new string[] { "OceanTomahawk" })]
public class CoralCaltrop : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 10);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CoralCaltropPro>();
		((ModItem)this).Item.shootSpeed = 7f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(100);
		obj.AddIngredient(275, 2);
		obj.AddTile(16);
		obj.Register();
	}
}
