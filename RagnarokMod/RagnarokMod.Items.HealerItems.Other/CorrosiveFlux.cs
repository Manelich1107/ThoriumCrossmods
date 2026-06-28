using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.FurnitureAcidwood;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.Other;

public class CorrosiveFlux : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 24;
		base.isHealer = true;
		base.healDisplay = true;
		base.radiantLifeCost = 3;
		((Entity)((ModItem)this).Item).width = 30;
		((ModItem)this).Item.mana = 8;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityGreenBuyPrice;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CorrosiveFluxPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		Vector2 newVelocity = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(-20f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity.X, newVelocity.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity2 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(0f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity2.X, newVelocity2.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity3 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(20f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity3.X, newVelocity3.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<Acidwood>(), 30);
		recipe.AddIngredient(ModContent.ItemType<SulphuricScale>(), 12);
		recipe.AddTile(16);
		recipe.Register();
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Irradiated>(), 60, false);
	}
}
