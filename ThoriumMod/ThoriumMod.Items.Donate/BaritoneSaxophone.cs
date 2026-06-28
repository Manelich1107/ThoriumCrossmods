using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.Donate;

public class BaritoneSaxophone : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<ResourceGrabRange>(2);
		Empowerments.AddInfo<ResourceMaximum>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 54;
		base.InspirationCost = 3;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 46;
		((ModItem)this).Item.useAnimation = 46;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.UseSound = ThoriumSounds.Baritone_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BaritoneSaxophonePro>();
		((ModItem)this).Item.shootSpeed = 6f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, 0f);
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
		return 1.5f;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		float distSQ = ((Entity)player).DistanceSQ(Main.MouseWorld);
		if (distSQ < 22500f)
		{
			cost = 3;
		}
		else if (distSQ < 122500f)
		{
			cost = 2;
		}
		else
		{
			cost = 1;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		float distSQ = ((Entity)player).DistanceSQ(Main.MouseWorld);
		if (distSQ < 22500f)
		{
			knockback *= 1.5f;
			velocity *= 0.5f;
			damage = (int)((float)damage * 1.25f);
			int numberProjectiles = 5;
			for (int i = 0; i < numberProjectiles; i++)
			{
				Vector2 perturbedSpeed = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(30f));
				float scale = 1f - Utils.NextFloat(Main.rand) * 0.3f;
				perturbedSpeed *= scale;
				Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		else if (distSQ < 122500f)
		{
			knockback *= 1f;
			velocity *= 1f;
			int numberProjectiles2 = 4;
			for (int j = 0; j < numberProjectiles2; j++)
			{
				Vector2 perturbedSpeed2 = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(15f));
				float scale2 = 1f - Utils.NextFloat(Main.rand) * 0.3f;
				perturbedSpeed2 *= scale2;
				Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed2, type, damage, knockback, ((Entity)player).whoAmI, 1f, 0f, 0f);
			}
		}
		else
		{
			knockback *= 0.5f;
			velocity *= 1.75f;
			damage = (int)((float)damage * 0.75f);
			int numberProjectiles3 = 3;
			for (int k = 0; k < numberProjectiles3; k++)
			{
				Vector2 perturbedSpeed3 = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(3f));
				float scale3 = 1f - Utils.NextFloat(Main.rand) * 0.3f;
				perturbedSpeed3 *= scale3;
				Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed3, type, damage, knockback, ((Entity)player).whoAmI, 2f, 0f, 0f);
			}
		}
		return false;
	}
}
