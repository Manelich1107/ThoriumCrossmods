using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.DemonBlood;

public class DemonBloodChainSaw : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.IsChainsaw[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 60;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 12;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.tileBoost = 1;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.axe = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item23;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DemonBloodChainSawPro>();
		((ModItem)this).Item.shootSpeed = 40f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DemonBloodShard>(), 7);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
