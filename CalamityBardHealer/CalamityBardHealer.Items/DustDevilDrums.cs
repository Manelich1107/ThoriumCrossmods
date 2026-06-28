using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace CalamityBardHealer.Items;

public class DustDevilDrums : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("InfernumMode");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<AquaticAbility>((byte)3, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)3, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 56;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 9;
		((ModItem)this).Item.useAnimation = 27;
		((ModItem)this).Item.damage = 92;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2.75f;
		((ModItem)this).Item.value = Item.sellPrice(0, 16, 0, 0);
		Mod infernum = default(Mod);
		if (ModLoader.TryGetMod("InfernumMode", ref infernum))
		{
			((ModItem)this).Item.rare = infernum.Find<ModRarity>("InfernumVassalRarity").Type;
			((ModItem)this).Item.shoot = ModContent.ProjectileType<DustDevil>();
		}
		else
		{
			((ModItem)this).Item.rare = 9;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 16f;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bongo;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == Main.myPlayer)
		{
			int p = player.itemAnimation / player.itemTime - 1;
			velocity = Utils.RotatedBy(velocity, (double)((float)p * ((float)Math.PI * 2f) / (float)((BardItem)this).GetInspirationCost(player) * (float)((Entity)player).direction), default(Vector2)) * -0.5f;
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, -1f, ((Vector2)(ref velocity)).Length(), Utils.NextBool(Main.rand, 4) ? 1f : 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		float attackTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
		if (attackTime < 0.3f && attackTime > 0.1f)
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
		}
		else if (attackTime < 0.8f && attackTime > 0.5f)
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
		}
		else
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)3;
		}
		player.compositeBackArm.rotation -= Utils.RotatedBy(Vector2.UnitY, (double)(attackTime * (float)Math.PI), default(Vector2)).X * ((float)Math.PI / 4f) / 3f * (float)((Entity)player).direction;
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-10f, 6f) * player.Directions;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
