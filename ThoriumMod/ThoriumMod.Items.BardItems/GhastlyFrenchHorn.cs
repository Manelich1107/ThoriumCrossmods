using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "FrenchHorn" })]
public class GhastlyFrenchHorn : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<CriticalStrikeChance>(3);
		Empowerments.AddInfo<Damage>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 96;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.scale = 0.9f;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = ThoriumSounds.FrenchHorn_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GhastlyFrenchHornPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, 2f);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity);
		muzzleOffset = muzzleOffset * 30f + Utils.RotatedBy(muzzleOffset, (double)((float)Math.PI / 2f * (float)((Entity)player).direction), default(Vector2)) * 10f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, Main.MouseWorld.X, Main.MouseWorld.Y, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3261, 12);
		obj.AddTile(134);
		obj.Register();
	}
}
