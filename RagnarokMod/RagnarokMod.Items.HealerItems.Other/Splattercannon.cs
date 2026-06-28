using System;
using CalamityMod;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.Other;

public class Splattercannon : ThoriumItem
{
	public static readonly SoundStyle clickclick = SoundID.Item149;

	public static readonly SoundStyle pow = SoundID.Item38;

	public static int maxProj = 64;

	public static int perLoad = 8;

	public int NumProjectiles = 8;

	public override void SetDefaults()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 85;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.reuseDelay = 8;
		base.isHealer = true;
		base.healDisplay = true;
		((ModItem)this).Item.holdStyle = 1;
		((ModItem)this).Item.UseSound = pow;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityYellowBuyPrice;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<Splattershot>();
		base.radiantLifeCost = 8;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-5f, 0f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).mouseWorldListener = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			if (NumProjectiles < maxProj)
			{
				if (player.statLife <= 0)
				{
					PlayerDeathReason pdr = PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(player.name.ToString() + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.TurnedToAmmo")));
					player.KillMe(pdr, 1000.0, 0, false);
					return false;
				}
				NumProjectiles += perLoad;
				return false;
			}
			return false;
		}
		PunchCameraModifier modifier = new PunchCameraModifier(((Entity)player).Center, new Vector2((float)(-((Entity)player).direction)), (float)(NumProjectiles / 4), 12f, 20, -1f, (string)null);
		Main.instance.CameraModifiers.Add((ICameraModifier)(object)modifier);
		for (int i = 0; i < NumProjectiles; i++)
		{
			Vector2 newVelocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(5f));
			newVelocity *= 4f - Utils.NextFloat(Main.rand, 0.3f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, newVelocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (player.statLife <= 0)
		{
			PlayerDeathReason pdr2 = PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(player.name.ToString() + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.Recoil")));
			player.KillMe(pdr2, 1000.0, 0, false);
			return false;
		}
		NumProjectiles = 8;
		return false;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		position -= Vector2.UnitY * 12f;
		type = ModContent.ProjectileType<Splattershot>();
		if (player.altFunctionUse == 2)
		{
			damage = 0;
			type = ModContent.ProjectileType<NoProj>();
			velocity = Vector2.Zero;
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 2f;
		}
		return 1f;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			if (NumProjectiles >= maxProj)
			{
				return false;
			}
			return true;
		}
		if (NumProjectiles == 0)
		{
			return false;
		}
		return true;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = pow;
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = clickclick;
		}
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		player.ChangeDir(Math.Sign((CalamityUtils.Calamity(player).mouseWorld - ((Entity)player).Center).X));
		float itemRotation = player.compositeFrontArm.rotation + (float)Math.PI / 2f * player.gravDir;
		Vector2 itemSize = default(Vector2);
		((Vector2)(ref itemSize))._002Ector(60f, 40f);
		Vector2 itemOrigin = default(Vector2);
		((Vector2)(ref itemOrigin))._002Ector(0f, 5f);
		Vector2 itemPosition = player.MountedCenter + Utils.ToRotationVector2(itemRotation) * 40f;
		CalamityUtils.CleanHoldStyle(player, itemRotation, itemPosition, itemSize, (Vector2?)itemOrigin, false, false, true);
	}

	public override void HoldStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		float itemRotation = player.compositeFrontArm.rotation + (float)Math.PI / 2f * player.gravDir;
		Vector2 itemSize = default(Vector2);
		((Vector2)(ref itemSize))._002Ector(60f, 40f);
		Vector2 itemOrigin = default(Vector2);
		((Vector2)(ref itemOrigin))._002Ector(0f, 5f);
		Vector2 itemPosition = player.MountedCenter + Utils.ToRotationVector2(itemRotation) * 40f;
		CalamityUtils.CleanHoldStyle(player, itemRotation, itemPosition, itemSize, (Vector2?)itemOrigin, false, false, true);
	}

	public override void UseItemFrame(Player player)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		player.ChangeDir(Math.Sign((CalamityUtils.Calamity(player).mouseWorld - ((Entity)player).Center).X));
		float animProgress = 1f - (float)player.itemTime / (float)player.itemTimeMax;
		float rotation = Utils.ToRotation(((Entity)player).Center - CalamityUtils.Calamity(player).mouseWorld) * player.gravDir + (float)Math.PI / 2f;
		if (animProgress < 0.4f)
		{
			rotation += -0.45f * (float)Math.Pow((0.4f - animProgress) / 0.4f, 2.0) * (float)((Entity)player).direction;
		}
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, rotation);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		float animProgress = 1f - (float)player.itemTime / (float)player.itemTimeMax;
		float rotation = Utils.ToRotation(((Entity)player).Center - CalamityUtils.Calamity(player).mouseWorld) * player.gravDir + (float)Math.PI / 2f;
		if (animProgress < 0.4f)
		{
			rotation += -0.45f * (float)Math.Pow((0.4f - animProgress) / 0.4f, 2.0) * (float)((Entity)player).direction;
		}
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, rotation);
	}
}
