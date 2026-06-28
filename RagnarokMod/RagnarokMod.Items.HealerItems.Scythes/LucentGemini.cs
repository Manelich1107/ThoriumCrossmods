using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class LucentGemini : ScytheItem, ILocalizedModType, IModType
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 410;
		base.scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 76;
		((Entity)((ModItem)this).Item).height = 74;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityCyanBuyPrice;
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LucentGeminiPro>();
		((ModItem)this).Item.reuseDelay = 8;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.autoReuse = false;
	}

	public override bool AltFunctionUse(Player player)
	{
		return CalamityUtils.Calamity(player).StratusStarburst >= 5 || ConstellationActive(player);
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).rightClickListener = true;
		CalamityUtils.Calamity(player).StratusStarburstResetTimer = (int)MathHelper.Max((float)CalamityUtils.Calamity(player).StratusStarburstResetTimer, 600f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			int constellationType = ModContent.ProjectileType<GeminiConstellation>();
			if (ConstellationDismissable(player))
			{
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile p = Main.projectile[i];
					if (((Entity)p).active && p.type == constellationType && p.owner == ((Entity)player).whoAmI)
					{
						p.ai[0] = 1f;
						p.timeLeft = (int)MathHelper.Min((float)p.timeLeft, 60f);
					}
				}
			}
			else if (!ConstellationActive(player))
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center + new Vector2(-125f, -100f), Vector2.Zero, constellationType, (int)((float)damage * 2f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			return false;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		type = ModContent.ProjectileType<LucentGeminiPro>();
	}

	private static bool ConstellationActive(Player player)
	{
		int type = ModContent.ProjectileType<GeminiConstellation>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (((Entity)p).active && p.type == type && p.owner == ((Entity)player).whoAmI)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ConstellationDismissable(Player player)
	{
		int type = ModContent.ProjectileType<GeminiConstellation>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (((Entity)p).active && p.type == type && p.owner == ((Entity)player).whoAmI && p.ai[1] == 1f)
			{
				return true;
			}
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
		recipe.AddIngredient(ModContent.ItemType<ExodiumCluster>(), 12);
		recipe.AddIngredient(ModContent.ItemType<Lumenyl>(), 8);
		recipe.AddIngredient(ModContent.ItemType<RuinousSoul>(), 4);
		recipe.AddIngredient(ModContent.ItemType<AstralRipper>(), 1);
		recipe.AddTile(134);
		recipe.Register();
	}
}
