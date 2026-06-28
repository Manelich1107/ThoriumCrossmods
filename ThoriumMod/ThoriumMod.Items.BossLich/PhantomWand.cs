using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossLich;

[LegacyName(new string[] { "CryptWand" })]
public class PhantomWand : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LichSpectre1>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 0f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		player.ChangeDir(Utils.ToDirectionInt(Main.MouseWorld.X > ((Entity)player).Center.X));
		int choice = (Utils.NextBool(Main.rand) ? ModContent.ProjectileType<LichSpectre1>() : ModContent.ProjectileType<LichSpectre2>());
		for (int i = 0; i < 4; i++)
		{
			float playSound = ((i == 0) ? 1f : 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(-60 * ((Entity)player).direction) + (float)Main.rand.Next(-20, 20), ((Entity)player).Center.Y - (float)Main.rand.Next(-10, 30), 0f, 0f, choice, damage, knockback, ((Entity)player).whoAmI, playSound, 0f, 0f);
		}
		return false;
	}
}
