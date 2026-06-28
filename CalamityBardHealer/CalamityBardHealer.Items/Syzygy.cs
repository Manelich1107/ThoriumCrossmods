using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class Syzygy : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.damage = 156;
		base.scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 84;
		((Entity)((ModItem)this).Item).height = 84;
		((ModItem)this).Item.value = Item.sellPrice(0, 22, 0, 0);
		((ModItem)this).Item.rare = 11;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.Syzygy>();
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (player.altFunctionUse == 2)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * -320f, type, damage, knockback, ((Entity)player).whoAmI, (float)(Main.rand.Next(2, 4) + 1) * 0.1f, (float)player.itemTime, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				for (int i = 0; i < Main.rand.Next(2) + 2; i++)
				{
					p2 = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<ElementalSyzygy>(), damage, knockback, ((Entity)player).whoAmI, Utils.NextBool(Main.rand, 2) ? (-10f) : 10f, Utils.NextFloat(Main.rand, (float)Math.PI * 2f) - (float)Math.PI, (Utils.NextBool(Main.rand, 2) ? (-24f) : 16f) * (float)Main.rand.Next(4, 17) * ((float)i * 0.5f + 1f));
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("TerraScythe").Type, 1).AddIngredient(3467, 5)
				.AddIngredient(calamity.Find<ModItem>("LifeAlloy").Type, 5)
				.AddIngredient(thorium.Find<ModItem>("CelestialFragment").Type, 5)
				.AddTile(412)
				.Register();
		}
	}

	public override float UseTimeMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 1.5f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 1.5f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
