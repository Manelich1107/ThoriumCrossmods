using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class TwilightStaff : ThoriumItem
{
	public static LocalizedText UsesManaAndLifeText { get; private set; }

	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		UsesManaAndLifeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "UsesManaAndLife", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.Ally;
		healAmount = 5;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.mana = 20;
		((ModItem)this).Item.damage = 16;
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item73;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<OrbShadow>();
		((ModItem)this).Item.shootSpeed = 2f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse != 2)
		{
			mult = 0f;
		}
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return player.statLife > 20 / player.GetThoriumPlayer().radiantLifeCost;
		}
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		TooltipLine tooltip = list.Find((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("UseMana"));
		if (tooltip != null)
		{
			tooltip.Text = UsesManaAndLifeText.Format(new object[2]
			{
				player.GetManaCost(((ModItem)this).Item),
				20 / player.GetThoriumPlayer().radiantLifeCost
			});
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		int shadow = ModContent.ProjectileType<OrbShadow>();
		int light = ModContent.ProjectileType<OrbLight>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && (projectile.type == shadow || projectile.type == light))
			{
				projectile.timeLeft = 10;
			}
		}
		if (player.altFunctionUse != 2)
		{
			int cost = 20 / player.GetThoriumPlayer().radiantLifeCost;
			player.statLife -= cost;
			player.statMana += ((ModItem)this).Item.mana;
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, shadow, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			CombatText.NewText(player.getRect(), CombatTextHelper.DamagedFriendlyReduced, cost, false, false);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, light, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyAdamantiteBarGroup, 12);
		obj.AddIngredient(528, 1);
		obj.AddIngredient(527, 1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 5);
		obj.AddIngredient(ModContent.ItemType<UnholyShards>(), 5);
		obj.AddTile(134);
		obj.Register();
	}
}
