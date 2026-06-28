using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "BlackDagger" })]
public class TheBlackDagger : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 20;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		shadowDamage = true;
		((Entity)((ModItem)this).Item).width = 31;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 0;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheBlackDaggerPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.reuseDelay = 10;
		}
		else
		{
			((ModItem)this).Item.reuseDelay = 0;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			float spread = 0.25f;
			float baseSpeed = ((Vector2)(ref velocity)).Length();
			double num = Math.Atan2(velocity.X, velocity.Y);
			double randomAngle = num + (double)(0.35f * spread);
			double randomAngle2 = num;
			double randomAngle3 = num - (double)(0.35f * spread);
			float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
			velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle2), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<TheBlackDaggerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}
}
