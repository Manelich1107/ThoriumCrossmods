using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class MagicalHarp : BardItem
{
	public override string Texture => "Terraria/Images/Item_494";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().vanillaBard;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.CloneDefaults(494);
		((ModItem)this).Item.mana = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EightNote>();
		((ModItem)this).Item.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("BardDamage");
		((BardItem)this).InspirationCost = 1;
		if (ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 0;
		}
		if (ModContent.GetInstance<ItemReworksConfig>().showItemReworks)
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		Vector2 mousePos = Main.MouseWorld - ((Entity)player).Center;
		float optMouseDist = ((Vector2)(ref mousePos)).Length() / ((float)Main.screenHeight / Main.GameViewMatrix.Zoom.Y);
		if (optMouseDist > 1f)
		{
			optMouseDist = 1f;
		}
		optMouseDist = optMouseDist * 2f - 1f;
		if (optMouseDist < -1f)
		{
			optMouseDist = -1f;
		}
		if (optMouseDist > 1f)
		{
			optMouseDist = 1f;
		}
		optMouseDist = (float)Math.Round(optMouseDist * (float)Player.musicNotes);
		optMouseDist = (Main.musicPitch = optMouseDist / (float)Player.musicNotes);
		SoundEngine.PlaySound(ref SoundID.Item26, (Vector2?)position, (SoundUpdateCallback)null);
		NetMessage.SendData(58, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, optMouseDist, 0f, 0f, 0, 0, 0);
		optMouseDist /= 1.5f;
		velocity = Utils.RotatedBy(velocity, (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 20f) - (float)Math.PI / 40f), default(Vector2)) * Math.Abs(1f + optMouseDist);
		type = (int)MathHelper.Min(78f, MathHelper.Lerp(79f, 76f, Math.Abs(optMouseDist + 1f) / 2f));
		type = type switch
		{
			76 => ModContent.ProjectileType<QuarterNote>(), 
			77 => ModContent.ProjectileType<EightNote>(), 
			_ => ModContent.ProjectileType<TiedEightNote>(), 
		};
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback * Math.Abs(1f + optMouseDist), ((Entity)player).whoAmI, 0f, 0f, 0f);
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
		player.itemLocation += Utils.RotatedBy(new Vector2(-8f, 4f) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
