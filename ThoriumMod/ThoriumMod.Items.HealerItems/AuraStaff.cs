using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "RegenStaff" })]
public class AuraStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 50;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AuraLife>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (player.altFunctionUse == 2)
		{
			if (Main.HoverItem != ((ModItem)this).Item && player.ownedProjectileCounts[ModContent.ProjectileType<AuraDefense>()] > 0)
			{
				mult = 0f;
			}
		}
		else if (Main.HoverItem != ((ModItem)this).Item && player.ownedProjectileCounts[ModContent.ProjectileType<AuraLife>()] > 0)
		{
			mult = 0f;
		}
	}

	private void DespawnOwnedAurasOfType(Player player, int type)
	{
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type)
			{
				projectile.Kill();
			}
		}
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		position = Main.MouseWorld;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int auraShadowType = ModContent.ProjectileType<AuraShadow>();
		int auraDefenseType = ModContent.ProjectileType<AuraDefense>();
		int auraLifeType = ModContent.ProjectileType<AuraLife>();
		DespawnOwnedAurasOfType(player, auraShadowType);
		int otherType;
		if (player.altFunctionUse == 2)
		{
			type = auraDefenseType;
			otherType = auraLifeType;
		}
		else
		{
			type = auraLifeType;
			otherType = auraDefenseType;
		}
		if (player.ownedProjectileCounts[type] > 0)
		{
			DespawnOwnedAurasOfType(player, type);
		}
		else
		{
			DespawnOwnedAurasOfType(player, otherType);
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, Main.myPlayer, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(520, 10);
		obj.AddIngredient(502, 6);
		obj.AddIngredient(528, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
