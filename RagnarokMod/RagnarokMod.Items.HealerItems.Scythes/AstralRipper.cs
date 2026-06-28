using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class AstralRipper : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 105;
		base.scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityCyanBuyPrice;
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AstralRipperPro>();
		((ModItem)this).Item.shootSpeed = 0.1f;
		((ModItem)this).Item.channel = true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useTime = 16;
			((ModItem)this).Item.useAnimation = 16;
			((ModItem)this).Item.channel = false;
			((ModItem)this).Item.noMelee = true;
		}
		else
		{
			((ModItem)this).Item.useTime = 30;
			((ModItem)this).Item.useAnimation = 30;
			((ModItem)this).Item.channel = true;
			((ModItem)this).Item.noMelee = false;
		}
		return ((ThoriumItem)this).CanUseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile p = Main.projectile[i];
				if (((Entity)p).active && p.owner == ((Entity)player).whoAmI && p.type == ModContent.ProjectileType<AstralRipperChargeSwing>())
				{
					return false;
				}
			}
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<AstralRipperChargeSwing>(), damage * 3, knockback * 1.5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			Projectile p2 = Main.projectile[j];
			if (((Entity)p2).active && p2.type == type && p2.owner == ((Entity)player).whoAmI)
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
		recipe.AddIngredient(ModContent.ItemType<AstralBar>(), 10);
		recipe.AddTile(412);
		recipe.Register();
	}
}
