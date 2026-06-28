using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public abstract class LotusItem<P, S> : ThoriumItem where P : ModProjectile where S : ModProjectile
{
	public int PrimaryType => ModContent.ProjectileType<P>();

	public int SecondaryType => ModContent.ProjectileType<S>();

	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 50;
		((ModItem)this).Item.useAnimation = 50;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0.25f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = PrimaryType;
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
		int primaryType = PrimaryType;
		int secondaryType = SecondaryType;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)player).whoAmI && (proj.type == primaryType || proj.type == secondaryType))
			{
				proj.Kill();
				proj.NetSync();
			}
		}
		return true;
	}
}
