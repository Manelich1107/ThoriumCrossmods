using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public class MortarStaff : ModItem
{
	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 54;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MortarStaffPro>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-8f, 0f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		player.ThoriumFindSentryRestingSpot(type, out position);
		Projectile.NewProjectileDirect((IEntitySource)(object)source, position, Vector2.UnitY * 15f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		player.UpdateMaxTurrets();
		return false;
	}
}
