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

public class BelchingSaxophone : BardItem
{
	public override string Texture => "CalamityMod/Items/Weapons/Magic/BelchingSaxophone";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Damage>((byte)2, 0);
		base.Empowerments.AddInfo<FlatDamage>((byte)3, 0);
		base.Empowerments.AddInfo<AquaticAbility>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.CloneDefaults(ModLoader.GetMod("CalamityMod").Find<ModItem>("BelchingSaxophone").Type);
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.mana = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AcidicReed>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((BardItem)this).InspirationCost = 1;
		((ModItem)this).Item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/Saxophone/Sax3", (SoundType)0);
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
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		if (Utils.NextBool(Main.rand))
		{
			Vector2 speed = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians((float)Main.rand.Next(-15, 16)), default(Vector2));
			((Vector2)(ref speed)).Normalize();
			speed *= 15f;
			speed.Y -= Math.Abs(speed.X) * 0.2f;
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, speed, ModContent.ProjectileType<AcidicSaxBubble>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		velocity.X += (float)Main.rand.Next(-40, 41) * 0.05f;
		velocity.Y += (float)Main.rand.Next(-40, 41) * 0.05f;
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		if (Utils.NextBool(Main.rand))
		{
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.75f, Utils.Next<int>(Main.rand, new int[3]
			{
				ModContent.ProjectileType<ToxicEightNote>(),
				ModContent.ProjectileType<ToxicQuarterNote>(),
				ModContent.ProjectileType<ToxicTiedEightNote>()
			}), (int)((double)damage * 0.75), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2(-16f, 4f) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
