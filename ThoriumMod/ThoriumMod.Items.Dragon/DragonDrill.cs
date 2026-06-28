using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Dragon;

public class DragonDrill : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.IsDrill[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 16;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 12;
		((ModItem)this).Item.useTime = 9;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.tileBoost = 0;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.pick = 160;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item23;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DragonsDrillPro>();
		((ModItem)this).Item.shootSpeed = 40f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GreenDragonScale>(), 12);
		obj.AddTile(134);
		obj.Register();
	}
}
