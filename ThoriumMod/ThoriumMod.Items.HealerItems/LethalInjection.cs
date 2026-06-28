using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class LethalInjection : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 42;
		isHealer = true;
		healType = HealType.Ally;
		healAmount = 3;
		healDisplay = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 3;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item17;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LethalInjectionPro>();
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.useAmmo = ModContent.ItemType<Syringe>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ((ModItem)this).Item.shoot, damage, knockback, Main.myPlayer, 0f, 0f, 0f);
		return false;
	}
}
