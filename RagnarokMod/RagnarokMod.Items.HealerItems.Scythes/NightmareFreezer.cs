using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class NightmareFreezer : ScytheItem
{
	public int counter = 0;

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 320;
		base.scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 55;
		((Entity)((ModItem)this).Item).height = 47;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<NightmareFreezerPro>();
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
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 velocity2 = ((Entity)player).Center - Main.MouseWorld;
		Vector2 vel = Utils.SafeNormalize(velocity2, Vector2.UnitX);
		float multiplier = -20f;
		counter++;
		Vector2 vel2 = Utils.RotatedBy(vel, (double)MathHelper.ToRadians(8f), default(Vector2));
		Vector2 vel3 = Utils.RotatedBy(vel, (double)MathHelper.ToRadians(-8f), default(Vector2));
		Vector2 vel4 = Utils.RotatedBy(vel, (double)MathHelper.ToRadians(4f), default(Vector2));
		Vector2 vel5 = Utils.RotatedBy(vel, (double)MathHelper.ToRadians(-4f), default(Vector2));
		if (counter == 1)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel * multiplier, ModContent.ProjectileType<NightmareFreezerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel2 * multiplier, ModContent.ProjectileType<NightmareFreezerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel3 * multiplier, ModContent.ProjectileType<NightmareFreezerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel4 * multiplier, ModContent.ProjectileType<NightmareFreezerPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel5 * multiplier, ModContent.ProjectileType<NightmareFreezerPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 2)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel * multiplier, ModContent.ProjectileType<NightmareFreezerPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel2 * multiplier, ModContent.ProjectileType<NightmareFreezerPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel3 * multiplier, ModContent.ProjectileType<NightmareFreezerPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel4 * multiplier, ModContent.ProjectileType<NightmareFreezerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel5 * multiplier, ModContent.ProjectileType<NightmareFreezerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			counter = 0;
		}
		return false;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.5f);
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<EndothermicEnergy>(), 10);
		recipe.AddIngredient(ModContent.ItemType<NightmareFuel>(), 10);
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}
}
