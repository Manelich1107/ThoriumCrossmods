using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class StellarSystem : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 50;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StellarSystemPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override void HoldItem(Player player)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		int pro1 = ((ModItem)this).Item.shoot;
		int pro2 = ModContent.ProjectileType<StellarSystemPro1>();
		int pro3 = ModContent.ProjectileType<StellarSystemPro2>();
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			float knockback = player.GetWeaponKnockback(((ModItem)this).Item, ((ModItem)this).Item.knockBack);
			IEntitySource source = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
			if (player.ownedProjectileCounts[pro1] < 1)
			{
				for (int k = 0; k < 6; k++)
				{
					Projectile.NewProjectileDirect(source, ((Entity)player).Center, new Vector2(0f, -2f), pro1, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, (float)k, 3f, 0f).originalDamage = ((ModItem)this).Item.damage;
				}
			}
			if (player.ownedProjectileCounts[pro2] < 1)
			{
				for (int i = 0; i < 4; i++)
				{
					Projectile.NewProjectileDirect(source, ((Entity)player).Center, new Vector2(1.5f, -0.5f), pro2, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, (float)i, 3f, 0f).originalDamage = ((ModItem)this).Item.damage;
				}
			}
			if (player.ownedProjectileCounts[pro3] < 1)
			{
				for (int j = 0; j < 2; j++)
				{
					Projectile.NewProjectileDirect(source, ((Entity)player).Center, new Vector2(-1.5f, -0.5f), pro3, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, (float)j, 3f, 0f).originalDamage = ((ModItem)this).Item.damage;
				}
			}
		}
		for (int l = 0; l < Main.maxProjectiles; l++)
		{
			Projectile projectile = Main.projectile[l];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && (projectile.type == pro1 || projectile.type == pro2 || projectile.type == pro3))
			{
				projectile.timeLeft = 10;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vec = Main.MouseWorld;
		float num102 = 25f;
		for (int i = 0; (float)i < num102; i++)
		{
			int dustType = Main.rand.Next(5) + 86;
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(5f, 5f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			int num104 = Dust.NewDust(vec, 0, 0, dustType, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = vec + vector12;
			Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 2f;
		}
		int pro1 = ((ModItem)this).Item.shoot;
		int pro2 = ModContent.ProjectileType<StellarSystemPro1>();
		int pro3 = ModContent.ProjectileType<StellarSystemPro2>();
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			Projectile projectile = Main.projectile[j];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.ai[1] == 3f && (projectile.type == pro1 || projectile.type == pro2 || projectile.type == pro3))
			{
				projectile.ai[1] = 0f;
				break;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleStellarSystem, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(117, 20);
		donatorRecipe.AddIngredient(3783, 2);
		donatorRecipe.AddIngredient(2161, 2);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
