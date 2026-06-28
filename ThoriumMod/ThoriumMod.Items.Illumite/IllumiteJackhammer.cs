using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Illumite;

public class IllumiteJackhammer : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumGlobalItem.IsJackhammer.Add(((ModItem)this).Item.type);
	}

	public override void SetDefaults()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 45;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 12;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.tileBoost = 1;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.hammer = 90;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 5.2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.UseSound = SoundID.Item23;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<IllumiteJackhammerPro>();
		((ModItem)this).Item.shootSpeed = 40f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IllumiteIngot>(), 7);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
