using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class JellySlicer : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 22;
		base.scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityOrangeBuyPrice;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GelScythePro1>();
		((ModItem)this).Item.shootSpeed = 0.1f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 velocity2 = ((Entity)player).Center - Main.MouseWorld;
		Vector2 vel = Utils.SafeNormalize(velocity2, Vector2.UnitX);
		float multiplier = -14f;
		int count = 3;
		float spread = MathHelper.ToRadians(15f);
		for (int i = 0; i < count; i++)
		{
			float rotation = MathHelper.Lerp(0f - spread, spread, (float)i / (float)(count - 1));
			Vector2 perturbedSpeed = Utils.RotatedBy(vel * multiplier, (double)rotation, default(Vector2));
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, perturbedSpeed, ModContent.ProjectileType<GelScythePro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<PurifiedGel>(), 12);
		recipe.AddTile(16);
		recipe.Register();
	}
}
