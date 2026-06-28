using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.DemonBlood;

public class DemonBloodCrossBow : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumGlobalPro.ItemSpawnsDemonBloodGenericProj.Add(((ModItem)this).Item.type);
	}

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 72;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 5;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.reuseDelay = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 64, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DemonBloodShard>(), 7);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
