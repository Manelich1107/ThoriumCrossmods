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

public class FlightoftheGoliath : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.damage = 45;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PlagueSwarmerMissile>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.scale = 0.8f;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/FlightoftheGoliath", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((BardItem)this).InspirationCost = 2;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		int j = Main.rand.Next(3);
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = -1; i <= 1; i++)
			{
				if (i != 0)
				{
					j += i;
					if (j > 2)
					{
						j = 0;
					}
					else if (j < 0)
					{
						j = 2;
					}
					if (j > 1)
					{
						((Vector2)(ref position))._002Ector(12f);
					}
					else if (j < 1)
					{
						((Vector2)(ref position))._002Ector(24f, 10f);
					}
					else
					{
						((Vector2)(ref position))._002Ector(36f, 8f);
					}
					position *= ((ModItem)this).Item.scale;
					int p = Projectile.NewProjectile((IEntitySource)(object)source, player.MountedCenter + Utils.RotatedBy(position * player.Directions, (double)player.fullRotation, default(Vector2)), Utils.RotatedBy(Vector2.UnitX, (double)(player.fullRotation + MathHelper.ToRadians((float)j + (float)(i + 1) * 7.5f) - Utils.NextFloat(Main.rand, (float)Math.PI / 4f) * 0.2f), default(Vector2)) * (float)((Entity)player).direction * ((Vector2)(ref velocity)).Length(), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 60f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
			}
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
		player.itemLocation -= new Vector2(4f, 1f) * player.Directions;
	}
}
