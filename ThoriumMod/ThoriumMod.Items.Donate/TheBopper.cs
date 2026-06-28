using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class TheBopper : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<EmpowermentProlongation>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 74;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item67;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheBopperPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(2f, 0f);
	}

	public override float PlayingSpeedMultiplier(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		float distSQ = ((Entity)player).DistanceSQ(Main.MouseWorld);
		if (distSQ < 22500f)
		{
			return 0.75f;
		}
		if (distSQ < 122500f)
		{
			return 1f;
		}
		return 1.25f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 28f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
		float distSQ = ((Entity)player).DistanceSQ(Main.MouseWorld);
		if (!(distSQ < 22500f))
		{
			if (distSQ < 122500f)
			{
				knockback *= 2f;
				type = ModContent.ProjectileType<TheBopperPro1>();
			}
			else
			{
				velocity *= 0.4f;
				damage *= 2;
				type = ModContent.ProjectileType<TheBopperPro2>();
			}
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).DistanceSQ(Main.MouseWorld) < 22500f)
		{
			float numberProjectiles = 5f;
			float rotation = MathHelper.ToRadians(12f);
			for (int i = 0; (float)i < numberProjectiles; i++)
			{
				Vector2 perturbedSpeed = Utils.RotatedBy(new Vector2(velocity.X * 1.4f, velocity.Y * 1.4f), (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 0.2f;
				Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			return false;
		}
		return true;
	}
}
