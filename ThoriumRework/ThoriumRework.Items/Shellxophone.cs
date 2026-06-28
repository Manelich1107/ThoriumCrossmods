using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class Shellxophone : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 5, false));
		base.Empowerments.AddInfo<Damage>((byte)4, 0);
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 52;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.reuseDelay = 24;
		((ModItem)this).Item.damage = 88;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 25, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ShellxophoneStrike>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bard_Horn;
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			if (ModContent.GetInstance<CompatConfig>().masterDropsAreNonExclusive)
			{
				((ModItem)this).Item.expert = true;
			}
			else
			{
				((ModItem)this).Item.master = true;
			}
		}
		((BardItem)this).InspirationCost = 1;
		((ThoriumItem)this).healType = (HealType)1;
		((ThoriumItem)this).healAmount = 1;
		((ThoriumItem)this).healDisplay = true;
		((ThoriumItem)this).isHealer = true;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (player.altFunctionUse == 2)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position + Utils.RotatedBy(new Vector2(-13f, 31f * (float)((Entity)player).direction), (double)Utils.ToRotation(velocity), default(Vector2)), velocity, ModContent.ProjectileType<ShellxophoneHealing>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Utils.RotatedBy(new Vector2(-13f, 31f * (float)((Entity)player).direction), (double)Utils.ToRotation(velocity), default(Vector2)), velocity * 1.25f, ModContent.ProjectileType<ShellxophoneBubble>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				velocity = Utils.RotatedBy(velocity, (double)((float)((Entity)player).direction * player.gravDir * (-(float)Math.PI / 4f)), default(Vector2));
				if (player.itemAnimation < player.itemAnimationMax)
				{
					return false;
				}
				p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Utils.RotatedBy(new Vector2(-6f, (float)(-((Entity)player).direction)), (double)Utils.ToRotation(velocity), default(Vector2)), velocity, ModContent.ProjectileType<ShellxophoneStrike>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 60f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override bool? BardUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useTime = 32;
			((ModItem)this).Item.useAnimation = 32;
			((ModItem)this).Item.reuseDelay = 32;
		}
		else
		{
			((ModItem)this).Item.useTime = 6;
			((ModItem)this).Item.useAnimation = 18;
			((ModItem)this).Item.reuseDelay = 24;
		}
		return ((BardItem)this).BardUseItem(player);
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		cost = ((player.altFunctionUse == 2) ? 10 : ((BardItem)this).InspirationCost);
	}

	public override bool AltFunctionUse(Player player)
	{
		return player.GetModPlayer<ThoriumPlayer>().bardResource > 10;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2(-6f, (float)(ModLoader.HasMod("Look") ? 16 : 14)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
