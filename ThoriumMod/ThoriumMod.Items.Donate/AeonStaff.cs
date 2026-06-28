using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "HerdingStaff" })]
public class AeonStaff : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 55;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.UseSound = SoundID.Item79;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ValeforPro>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-8f, 0f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		int valefor = ModContent.ProjectileType<ValeforPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == valefor)
			{
				projectile.Kill();
			}
		}
		player.ThoriumFindSentryRestingSpot(type, out position);
		Projectile.NewProjectileDirect((IEntitySource)(object)source, position, Vector2.UnitY * 15f, type, damage, knockback, ((Entity)player).whoAmI, (float)((Entity)player).direction, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		player.UpdateMaxTurrets();
		return false;
	}
}
