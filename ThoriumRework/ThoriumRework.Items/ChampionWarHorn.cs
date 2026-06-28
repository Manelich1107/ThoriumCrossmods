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

public class ChampionWarHorn : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(5, 6, false));
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<FlatDamage>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.damage = 28;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.ChampionWarHorn>();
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
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position += Utils.RotatedBy(new Vector2(44f, 10f * player.gravDir * (float)((Entity)player).direction), (double)Utils.ToRotation(velocity), default(Vector2));
			velocity = Utils.RotatedBy(velocity, (double)((float)((Entity)player).direction * player.gravDir * (-(float)Math.PI / 4f)), default(Vector2));
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 3 : 5), (float)(ModLoader.HasMod("Look") ? (-10) : (-8))) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
