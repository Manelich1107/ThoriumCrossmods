using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumLongbow : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 68;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 13, 50, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override bool CanConsumeAmmo(Item ammo, Player player)
	{
		return false;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		float spread = 0.25f;
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double num = Math.Atan2(velocity.X, velocity.Y);
		double randomAngle = num + (double)(0.25f * spread);
		double randomAngle2 = num;
		double randomAngle3 = num - (double)(0.25f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
		velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), ModContent.ProjectileType<TerrariumLongbowPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), ModContent.ProjectileType<TerrariumLongbowPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * 1.35f * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * 1.35f * randomSpeed * (float)Math.Cos(randomAngle2), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 9);
		obj.AddTile(412);
		obj.Register();
	}
}
