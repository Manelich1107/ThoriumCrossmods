using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class WyvernSlayer : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 135;
		((ModItem)this).Item.crit = 26;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item45;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<Shockwave>();
		((ModItem)this).Item.shootSpeed = 7f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.noMelee = true;
			((ModItem)this).Item.noUseGraphic = true;
		}
		else
		{
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.noMelee = false;
			((ModItem)this).Item.noUseGraphic = false;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<WyvernSlayerPro>(), damage, 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			float spread = 0.25f;
			float baseSpeed = ((Vector2)(ref velocity)).Length();
			double num = Math.Atan2(velocity.X, velocity.Y);
			double randomAngle = num + (double)(0.45f * spread);
			double randomAngle2 = num;
			double randomAngle3 = num - (double)(0.45f * spread);
			float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			int shockwave = ModContent.ProjectileType<Shockwave>();
			int damage2 = (int)((double)damage * 0.5);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), shockwave, damage2, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), shockwave, damage2, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle2), shockwave, damage2, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}
}
