using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class StellarRod : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StellarRodPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool CanUseItem(Player player)
	{
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.ModProjectile is StellarRodProBase { HasLocation: false })
			{
				return true;
			}
		}
		return false;
	}

	public override void HoldItem(Player player)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		int pro1 = ((ModItem)this).Item.shoot;
		int pro2 = ModContent.ProjectileType<StellarRodPro2>();
		int pro3 = ModContent.ProjectileType<StellarRodPro3>();
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			float knockback = player.GetWeaponKnockback(((ModItem)this).Item, ((ModItem)this).Item.knockBack);
			IEntitySource source = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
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
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.ModProjectile is StellarRodProBase { HasLocation: false } stellar)
			{
				stellar.SetLocation(Main.MouseWorld);
				break;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleStellarRod, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(621, 20);
		donatorRecipe.AddIngredient(75, 10);
		donatorRecipe.AddIngredient(520, 5);
		donatorRecipe.AddIngredient(521, 5);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
