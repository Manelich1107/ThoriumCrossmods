using CalamityMod;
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
using ThoriumMod.Items.BossThePrimordials.Dream;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.Items.Titan;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class Aphelion : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 900;
		base.scytheSoulCharge = 5;
		((Entity)((ModItem)this).Item).width = 224;
		((Entity)((ModItem)this).Item).height = 282;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<ExoticRainbow>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AphelionPro>();
		((ModItem)this).Item.channel = true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return false;
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).rightClickListener = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (((Entity)p).active && p.type == type && p.owner == ((Entity)player).whoAmI)
			{
				return false;
			}
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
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
		recipe.AddIngredient(ModContent.ItemType<MiracleMatter>(), 1);
		recipe.AddIngredient(ModContent.ItemType<ProfanedScythe>(), 1);
		recipe.AddIngredient(ModContent.ItemType<TerrariumHolyScythe>(), 1);
		recipe.AddIngredient(ModContent.ItemType<RealitySlasher>(), 1);
		recipe.AddIngredient(ModContent.ItemType<TitanScythe>(), 1);
		recipe.AddTile<DraedonsForge>();
		recipe.Register();
	}
}
