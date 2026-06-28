using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.Other;

public class Virusprayer : ThoriumItem
{
	private int numProjectiles = 0;

	public override void SetDefaults()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 244;
		base.isHealer = true;
		base.healDisplay = true;
		base.radiantLifeCost = 8;
		((Entity)((ModItem)this).Item).width = 56;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<VirusprayerPro1>();
		((ModItem)this).Item.shootSpeed = 20f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, -2f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		numProjectiles = Main.rand.Next(3, 6);
		for (int i = 0; i < numProjectiles; i++)
		{
			Vector2 newVelocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(15f));
			newVelocity *= Utils.NextFloat(Main.rand, 0.75f, 1.3f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, newVelocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		numProjectiles = Main.rand.Next(1, 3);
		for (int j = 0; j < numProjectiles; j++)
		{
			Vector2 newVelocity2 = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(10f));
			newVelocity2 *= Utils.NextFloat(Main.rand, 1.1f, 1.5f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, newVelocity2, ModContent.ProjectileType<VirusprayerPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 150, false);
	}
}
