using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class BowofLight : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 300;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 50, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(-12);
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BowofLightPro1>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y, velocity.X, velocity.Y, ModContent.ProjectileType<BowofLightPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return true;
	}
}
