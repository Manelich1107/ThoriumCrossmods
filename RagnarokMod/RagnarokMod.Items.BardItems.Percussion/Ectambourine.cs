using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Percussion;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;

namespace RagnarokMod.Items.BardItems.Percussion;

public class Ectambourine : ShadeWoodTambourine
{
	public override void SetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<MovementSpeed>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<JumpHeight>((byte)3, 0);
		((BardItem)this).Empowerments.AddInfo<FlightTime>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		((ShadeWoodTambourine)this).SetBardDefaults();
		((ModItem)this).Item.damage = 320;
		((BardItem)this).InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EctambourinePro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] > 0;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		cost = ((player.altFunctionUse != 2) ? 1 : 0);
	}

	public override bool CanPlayInstrument(Player player)
	{
		return true;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.noUseGraphic = true;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == ((ModItem)this).Item.shoot)
				{
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<EctambourineProJingle>(), damage, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			return false;
		}
		((ModItem)this).Item.noUseGraphic = false;
		return true;
	}

	public override void AddRecipes()
	{
	}
}
