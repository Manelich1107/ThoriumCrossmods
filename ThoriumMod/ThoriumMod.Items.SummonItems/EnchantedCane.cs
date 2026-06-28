using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

[LegacyName(new string[] { "EnchantedBar", "EnchantedBarrierWand" })]
public class EnchantedCane : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.Pulse;
		((ModItem)this).Item.buffType = ModContent.BuffType<EnchantedCaneBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EnchantedCanePro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type)
			{
				projectile.ai[0] = 0f;
				projectile.NetSync();
			}
		}
		Projectile.NewProjectileDirect((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
		return false;
	}
}
