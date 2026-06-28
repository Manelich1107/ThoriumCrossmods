using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.ThrownItems;

public class BaseballBat : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BaseballPro>();
		((ModItem)this).Item.shootSpeed = 0f;
		((ModItem)this).Item.useAmmo = ModContent.ItemType<Baseball>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 0f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			((ModItem)this).Item.noUseGraphic = false;
			((ModItem)this).Item.UseSound = SoundID.Item18;
			((ModItem)this).Item.useAmmo = 0;
		}
		else
		{
			((ModItem)this).Item.noUseGraphic = true;
			((ModItem)this).Item.UseSound = SoundID.Item19;
			((ModItem)this).Item.useAmmo = ModContent.ItemType<Baseball>();
		}
	}

	public override void HoldItem(Player player)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2 || player.itemAnimation <= 0 || player.itemAnimation >= ((ModItem)this).Item.useAnimation - 2)
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.type == ((ModItem)this).Item.shoot && ((Entity)player).DistanceSQ(((Entity)projectile).Center) < 2116f)
			{
				projectile.owner = ((Entity)player).whoAmI;
				projectile.ai[0] = 1f;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(((Entity)player).direction * 20), ((Entity)player).Center.Y, (float)((Entity)player).direction * 0.05f, -7.5f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}
}
