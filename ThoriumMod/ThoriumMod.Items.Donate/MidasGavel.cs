using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "MidasMallet" })]
public class MidasGavel : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(1, 0, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.UseSound = SoundID.Item18;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MidasGavelPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		float spread = 0.25f;
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double num = Math.Atan2(velocity.X, velocity.Y);
		double randomAngle = num + (double)(0.65f * spread);
		double randomAngle2 = num;
		double randomAngle3 = num - (double)(0.65f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * 1.45f * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * 1.45f * randomSpeed * (float)Math.Cos(randomAngle), type, (int)((float)damage * 0.25f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * 1.45f * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * 1.45f * randomSpeed * (float)Math.Cos(randomAngle3), type, (int)((float)damage * 0.25f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * 1.45f * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * 1.45f * randomSpeed * (float)Math.Cos(randomAngle2), type, (int)((float)damage * 0.25f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 87, 0f, 0f, 0, default(Color), 0.75f);
		Main.dust[dust].noGravity = true;
	}
}
