using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class HoneyRecorder : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<ResourceGrabRange>(2);
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetBardDefaults()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 18;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.scale = 0.8f;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = ThoriumSounds.Flute_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HoneyRecorderPro>();
		((ModItem)this).Item.shootSpeed = 7.5f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(2f, -2f);
	}

	public override void BardUseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item17 : ThoriumSounds.Flute_Sound);
	}

	public override float PlayingSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f / 3f;
		}
		return 1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			if (player.strongBees)
			{
				damage = (int)((float)damage * 0.75f);
				knockback *= 1.3333334f;
				type = ModContent.ProjectileType<BardBee2>();
			}
			else
			{
				damage /= 2;
				type = ModContent.ProjectileType<BardBee>();
			}
		}
		else
		{
			Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
			if (MiscHelper.CanHitLine(position, position + muzzleOffset))
			{
				position += muzzleOffset;
			}
			damage = 0;
			velocity *= 0.83f;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			int numberProjectiles = 3;
			for (int i = 0; i < numberProjectiles; i++)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position + new Vector2((float)(-40 * ((Entity)player).direction + Main.rand.Next(-25, 26)), (float)(-Main.rand.Next(-10, 30))), velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2431, 12);
		obj.AddIngredient(1125, 6);
		obj.AddTile(16);
		obj.Register();
	}
}
