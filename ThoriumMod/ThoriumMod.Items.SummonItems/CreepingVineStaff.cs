using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;

namespace ThoriumMod.Items.SummonItems;

public class CreepingVineStaff : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 15;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 54, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CreepingVineStaffPro>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectileDirect((IEntitySource)(object)source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, Main.MouseWorld.X, Main.MouseWorld.Y, 0f).originalDamage = ((ModItem)this).Item.damage;
		player.UpdateMaxTurrets();
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(331, 12);
		obj.AddIngredient(210, 4);
		obj.AddIngredient(209, 2);
		obj.AddTile(16);
		obj.Register();
	}
}
