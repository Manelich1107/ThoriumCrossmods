using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class SnarkyGun : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 38;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.UseSound = SoundID.Item17;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SnarkyGunPro>();
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 0f);
	}

	public override bool CanConsumeAmmo(Item ammo, Player player)
	{
		return player.altFunctionUse != 2;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item37;
		}
		else
		{
			((ModItem)this).Item.UseSound = SoundID.Item17;
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 2f;
		}
		return player.GetThoriumPlayer().itemSnarkyGunStage switch
		{
			SnarkyGunStage.Basic => 1.25f, 
			SnarkyGunStage.Explosive => 0.5f, 
			SnarkyGunStage.Fire => 1f, 
			SnarkyGunStage.Ice => 1f, 
			SnarkyGunStage.Homing => 1f, 
			_ => 1f, 
		};
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 20f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (type == 14)
		{
			type = ModContent.ProjectileType<SnarkyGunPro>();
		}
		if (player.altFunctionUse == 2)
		{
			thoriumPlayer.itemSnarkyGunFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemSnarkyGunStage);
		}
		else
		{
			float eggChoice = 0f;
			if (thoriumPlayer.itemSnarkyGunStage == SnarkyGunStage.Explosive)
			{
				eggChoice = 1f;
				damage *= 2;
			}
			else
			{
				Vector2 perturbedSpeed = Utils.RotatedByRandom(new Vector2(velocity.X, velocity.Y), (double)MathHelper.ToRadians(3f));
				velocity.X = perturbedSpeed.X;
				velocity.Y = perturbedSpeed.Y;
				if (thoriumPlayer.itemSnarkyGunStage == SnarkyGunStage.Fire)
				{
					eggChoice = 2f;
				}
				else if (thoriumPlayer.itemSnarkyGunStage == SnarkyGunStage.Ice)
				{
					eggChoice = 3f;
				}
				else if (thoriumPlayer.itemSnarkyGunStage == SnarkyGunStage.Homing)
				{
					eggChoice = 4f;
				}
			}
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, eggChoice, 0f, 0f);
		}
		return false;
	}
}
