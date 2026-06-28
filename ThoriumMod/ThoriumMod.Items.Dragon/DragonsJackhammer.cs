using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Dragon;

[LegacyName(new string[] { "DragonsHammer" })]
public class DragonsJackhammer : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumGlobalItem.IsJackhammer.Add(((ModItem)this).Item.type);
	}

	public override void SetDefaults()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 15;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 12;
		((ModItem)this).Item.useTime = 9;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.tileBoost = 0;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.hammer = 80;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item23;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DragonsJackhammerPro>();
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
