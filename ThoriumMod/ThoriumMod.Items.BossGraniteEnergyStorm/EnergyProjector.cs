using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossGraniteEnergyStorm;

public class EnergyProjector : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item72;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraniteBarrier>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, -6f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		int barrier = ModContent.ProjectileType<GraniteBarrier>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == barrier)
			{
				projectile.Kill();
			}
		}
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 15, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 200, default(Color), 1.15f).noGravity = true;
		}
		for (int j = 0; j < 12; j++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, barrier, damage, knockback, ((Entity)player).whoAmI, (float)j, 0f, 0f);
		}
		return true;
	}
}
