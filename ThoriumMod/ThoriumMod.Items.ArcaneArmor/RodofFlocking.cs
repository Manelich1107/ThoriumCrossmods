using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.ArcaneArmor;

[LegacyName(new string[] { "RodFlocking" })]
public class RodofFlocking : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RodofFlockingPro1>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, -14f);
	}

	public override bool CanUseItem(Player player)
	{
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.ModProjectile is RodofFlockingProBase { HasLocation: false })
			{
				return true;
			}
		}
		return false;
	}

	public override void HoldItem(Player player)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		int pro1 = ((ModItem)this).Item.shoot;
		int pro2 = ModContent.ProjectileType<RodofFlockingPro2>();
		int pro3 = ModContent.ProjectileType<RodofFlockingPro3>();
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			IEntitySource source = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
			float knockback = player.GetWeaponKnockback(((ModItem)this).Item, ((ModItem)this).Item.knockBack);
			if (player.ownedProjectileCounts[pro1] < 1)
			{
				Projectile.NewProjectileDirect(source, ((Entity)player).Center, new Vector2(0f, -2f), pro1, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
			}
			if (player.ownedProjectileCounts[pro2] < 1)
			{
				Projectile.NewProjectileDirect(source, ((Entity)player).Center, new Vector2(1.5f, -0.5f), pro2, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
			}
			if (player.ownedProjectileCounts[pro3] < 1)
			{
				Projectile.NewProjectileDirect(source, ((Entity)player).Center, new Vector2(-1.5f, -0.5f), pro3, ((ModItem)this).Item.damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
			}
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && (projectile.type == pro1 || projectile.type == pro2 || projectile.type == pro3))
			{
				projectile.timeLeft = 10;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.ModProjectile is RodofFlockingProBase { HasLocation: false } bird)
			{
				bird.SetLocation(Main.MouseWorld);
				break;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(320, 8);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
