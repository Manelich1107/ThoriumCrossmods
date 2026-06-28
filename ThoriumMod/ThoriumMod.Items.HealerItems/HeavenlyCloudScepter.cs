using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "HealingRain" })]
public class HeavenlyCloudScepter : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.mana = 50;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		isHealer = true;
		healType = HealType.AllyAndPlayer;
		healAmount = 0;
		healDisplay = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0.25f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item45;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HeavenlyCloudScepterPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		position = Main.MouseWorld;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		int holyRainCloudType = ModContent.ProjectileType<HeavenlyCloudScepterPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == holyRainCloudType)
			{
				projectile.Kill();
			}
		}
		return true;
	}
}
