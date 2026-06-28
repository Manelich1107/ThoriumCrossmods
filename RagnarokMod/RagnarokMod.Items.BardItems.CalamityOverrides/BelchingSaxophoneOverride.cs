using System;
using CalamityMod;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.CalamityOverrides;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.CalamityOverrides;

public class BelchingSaxophoneOverride : BardItem, ILocalizedModType, IModType
{
	public const int BaseDamage = 32;

	private int counter = 0;

	public override string Texture => "CalamityMod/Items/Weapons/Magic/BelchingSaxophone";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<ResourceMaximum>((byte)2, 0);
		base.Empowerments.AddInfo<ResourceRegen>((byte)5, 0);
	}

	public override void SetBardDefaults()
	{
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.damage = 32;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPinkBuyPrice;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AcidicReedOverride>();
		((ModItem)this).Item.shootSpeed = 20f;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		counter++;
		if (Utils.NextBool(Main.rand))
		{
			Vector2 speed = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians((float)Main.rand.Next(-15, 16)), default(Vector2));
			((Vector2)(ref speed)).Normalize();
			speed *= 15f;
			speed.Y -= Math.Abs(speed.X) * 0.2f;
			Projectile.NewProjectile((IEntitySource)(object)source, position, speed, ModContent.ProjectileType<AcidicSaxBubbleOverride>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		velocity.X += (float)Main.rand.Next(-40, 41) * 0.05f;
		velocity.Y += (float)Main.rand.Next(-40, 41) * 0.05f;
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (counter % 2 == 0) ? 1f : 0f, 0f, 0f);
		if (Utils.NextBool(Main.rand))
		{
			int noteProj = Utils.SelectRandom<int>(Main.rand, new int[3] { 76, 77, 78 });
			int note = Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 0.75f, velocity.Y * 0.75f, noteProj, (int)((double)damage * 0.75), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			if (CalamityUtils.WithinBounds(note, Main.maxProjectiles))
			{
				Main.projectile[note].DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
				Main.projectile[note].usesLocalNPCImmunity = true;
				Main.projectile[note].localNPCHitCooldown = 10;
			}
		}
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, 14f);
	}
}
