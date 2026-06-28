using System.Collections.Generic;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.String;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.String;

public class CorroslimeBass : BardItem, ILocalizedModType, IModType
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2]
	{
		CorroslimeBassPro.ProjperSplit,
		CorroslimeBassPro.MaxSplits
	});

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
		base.Empowerments.AddInfo<InvincibilityFrames>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 50;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 25;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLightRedBuyPrice;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = RagnarokModSounds.corroslimebass;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CorroslimeBassPro>();
		((ModItem)this).Item.shootSpeed = 20f;
		((ModItem)this).Item.holdStyle = 5;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			List<int> toSplit = new List<int>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.owner == ((Entity)player).whoAmI && proj.type == type && proj.ModProjectile is CorroslimeBassPro modProj && modProj.SplitCount < CorroslimeBassPro.MaxSplits)
				{
					toSplit.Add(i);
				}
			}
			foreach (int index in toSplit)
			{
				Projectile proj2 = Main.projectile[index];
				if (((Entity)proj2).active && proj2.ModProjectile is CorroslimeBassPro modProj2)
				{
					modProj2.SplitProjectile();
				}
			}
			return false;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<CorroslimeBassPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override float UseTimeMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 0.5f : 1f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 0.5f : 1f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-15f, 16f);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-15f, 16f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = new Vector2(-15f, 16f) * player.Directions;
		player.itemLocation += offset;
	}
}
