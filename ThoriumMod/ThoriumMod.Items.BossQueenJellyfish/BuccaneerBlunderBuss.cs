using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossQueenJellyfish;

[LegacyName(new string[] { "BlunderBuss" })]
public class BuccaneerBlunderBuss : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 38;
		((ModItem)this).Item.useAnimation = 38;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item14;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		float spread = 0.25f;
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double num = Math.Atan2(velocity.X, velocity.Y);
		double randomAngle = num + (double)(0.5f * spread);
		double randomAngle2 = num + (double)(0.25f * spread);
		double randomAngle3 = num;
		double randomAngle4 = num - (double)(0.25f * spread);
		double randomAngle5 = num - (double)(0.5f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
		velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle5), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle5), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle2), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle4), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle4), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}
}
