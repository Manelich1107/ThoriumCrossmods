using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.HealerItems;

public class FeatherBarrierRod : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.mana = 15;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 16;
		((ModItem)this).Item.crit = 6;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item24;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FeatherBarrierPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		int barrier = ModContent.ProjectileType<FeatherBarrier>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == barrier)
			{
				projectile.Kill();
			}
		}
		AttachedEntityEntitySource_Parent entitySource = new AttachedEntityEntitySource_Parent((Entity)(object)player, (Entity)(object)player);
		for (int k = 0; k < FeatherBarrier.Count; k++)
		{
			Projectile.NewProjectile((IEntitySource)(object)entitySource, ((Entity)player).Center, Vector2.Zero, barrier, damage, knockback, ((Entity)player).whoAmI, (float)k, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(320, 8);
		obj.AddTile(ModContent.TileType<ArcaneArmorFabricator>());
		obj.Register();
	}
}
