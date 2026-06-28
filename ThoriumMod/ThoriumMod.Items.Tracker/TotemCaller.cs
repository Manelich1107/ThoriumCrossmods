using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "HagTotemCaller" })]
public class TotemCaller : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.mana = 20;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FieryTotemPlaced>();
	}

	public override Vector2? HoldoutOrigin()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(2f, 2f);
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			player.itemLocation += new Vector2((float)(-10 * ((Entity)player).direction), -14f * player.gravDir);
		}
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse == 2)
		{
			mult = 0f;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 4;
			((ModItem)this).Item.UseSound = SoundID.Item9;
		}
		else
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.UseSound = SoundID.Item44;
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 5f;
		}
		return 1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			thoriumPlayer.itemTotemCallerFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemTotemCallerStage);
		}
		else
		{
			int spawnType = thoriumPlayer.itemTotemCallerStage switch
			{
				TotemCallerStage.Fire => ModContent.ProjectileType<FieryTotemPlaced>(), 
				TotemCallerStage.Earth => ModContent.ProjectileType<GroundedTotemPlaced>(), 
				TotemCallerStage.Wind => ModContent.ProjectileType<WindyTotemPlaced>(), 
				TotemCallerStage.Water => ModContent.ProjectileType<MistyTotemPlaced>(), 
				_ => 0, 
			};
			if (spawnType > 0)
			{
				player.ThoriumFindSentryRestingSpot(spawnType, out position);
				Projectile.NewProjectileDirect((IEntitySource)(object)source, position, Vector2.UnitY * 15f, spawnType, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
				player.UpdateMaxTurrets();
			}
		}
		return false;
	}
}
