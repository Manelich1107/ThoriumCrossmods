using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class AnahitasArpeggio : BardItem
{
	public override string Texture => "CalamityMod/Items/Weapons/Magic/AnahitasArpeggio";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)2, 0);
		base.Empowerments.AddInfo<AquaticAbility>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.CloneDefaults(ModLoader.GetMod("CalamityMod").Find<ModItem>("AnahitasArpeggio").Type);
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.mana = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AnahitasArpeggioNote>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/AnahitasArpeggio", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((BardItem)this).InspirationCost = 1;
		if (ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 0;
		}
		if (ModContent.GetInstance<BalanceConfig>().showItemChanges)
		{
			((ModItem)this).Item.StatsModifiedBy.Add(((ModType)this).Mod);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		Vector2 mouseDist = Main.MouseWorld - player.MountedCenter;
		float soundMult = ((Vector2)(ref mouseDist)).Length() / ((float)Main.screenHeight / 2f);
		if (soundMult > 1f)
		{
			soundMult = 1f;
		}
		float soundPitch = soundMult * 2f - 1f;
		soundPitch = MathHelper.Clamp(soundPitch, -1f, 1f);
		velocity.X += Utils.NextFloat(Main.rand, -0.75f, 0.75f);
		velocity.Y += Utils.NextFloat(Main.rand, -0.75f, 0.75f);
		velocity.X *= soundMult + 0.25f;
		velocity.Y *= soundMult + 0.25f;
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, soundPitch, 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (ModLoader.HasMod("Look") && player.compositeFrontArm.enabled && player.itemAnimation > 0)
		{
			float attackTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)((attackTime > 0.66f || attackTime < 0.33f) ? 3 : 2);
			player.compositeFrontArm.rotation -= attackTime * ((float)Math.PI / 4f) * 0.1f * (float)((Entity)player).direction * player.gravDir;
		}
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2(-16f, 12f) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
