using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.Other;

[LegacyName(new string[] { "Fractal" })]
public class Asterion : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 120;
		base.isHealer = true;
		base.healDisplay = true;
		((Entity)((ModItem)this).Item).width = 60;
		((ModItem)this).Item.mana = 12;
		((Entity)((ModItem)this).Item).height = 66;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.reuseDelay = 48;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5.2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FractalOrb>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	private static bool ConstellationActive(Player player)
	{
		int type = ModContent.ProjectileType<AsterionConstellation>();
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
		int type = ModContent.ProjectileType<AsterionConstellation>();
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

	public override bool AltFunctionUse(Player player)
	{
		return CalamityUtils.Calamity(player).StratusStarburst >= 5 || ConstellationActive(player);
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).StratusStarburstResetTimer = (int)MathHelper.Max((float)CalamityUtils.Calamity(player).StratusStarburstResetTimer, 600f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			if (ConstellationDismissable(player))
			{
				type = ModContent.ProjectileType<AsterionConstellation>();
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile p = Main.projectile[i];
					if (((Entity)p).active && p.type == type && p.owner == ((Entity)player).whoAmI)
					{
						p.ai[0] = 1f;
					}
					p.timeLeft = (int)MathHelper.Min((float)p.timeLeft, 60f);
				}
			}
			else if (!ConstellationActive(player))
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center + new Vector2(-125f, -100f), Vector2.Zero, ModContent.ProjectileType<AsterionConstellation>(), (int)((float)damage * 4f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			return false;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<ExodiumCluster>(), 12);
		recipe.AddIngredient(ModContent.ItemType<Lumenyl>(), 8);
		recipe.AddIngredient(ModContent.ItemType<RuinousSoul>(), 4);
		recipe.AddIngredient(ModContent.ItemType<Prisma>(), 1);
		recipe.AddTile(134);
		recipe.Register();
	}
}
