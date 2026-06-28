using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Thorium;

public class ThoriumSpear : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Spears[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 13;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 31;
		((ModItem)this).Item.useAnimation = 31;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 28, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ThoriumSpearPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ThoriumBar>(), 8);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ThoriumAnvil>());
		obj.Register();
	}
}
