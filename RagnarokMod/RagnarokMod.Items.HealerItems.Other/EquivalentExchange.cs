using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Healer;

namespace RagnarokMod.Items.HealerItems.Other;

public class EquivalentExchange : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 34;
		base.isHealer = true;
		base.healDisplay = true;
		base.radiantLifeCost = 4;
		base.healType = (HealType)4;
		base.healAmount = 4;
		((Entity)((ModItem)this).Item).width = 30;
		((ModItem)this).Item.mana = 6;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityOrangeBuyPrice;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BloodTransfusionPro>();
		((ModItem)this).Item.shootSpeed = 13f;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.5f, velocity.Y * 1.5f, ModContent.ProjectileType<TheGoodBookPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override float UseTimeMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 0.75f : 1f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 0.75f : 1f;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<LeechBolt>(), 1);
		recipe.AddIngredient(ModContent.ItemType<TheGoodBook>(), 1);
		recipe.AddIngredient(1257, 4);
		recipe.AddIngredient(1329, 4);
		recipe.AddIngredient(ModContent.ItemType<AerialiteBar>(), 8);
		recipe.AddTile(16);
		recipe.Register();
	}
}
