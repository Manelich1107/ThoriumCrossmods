using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class SonicAmplifier : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<EmpowermentProlongation>(3);
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetBardDefaults()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 275;
		((ModItem)this).Item.crit = 16;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.UseSound = SoundID.Item56;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SonicAmplifierPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 3;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void BardUseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item92 : SoundID.Item56);
	}

	public override float UseTimeMultiplier(Player player)
	{
		return (player.altFunctionUse != 2) ? 1 : 3;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer();
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.9f, ModContent.ProjectileType<SonicAmplifierPro2>(), (int)((float)damage * 1.5f), 15f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 1.15f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}
}
