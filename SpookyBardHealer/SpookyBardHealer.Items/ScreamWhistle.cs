using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class ScreamWhistle : BardItem
{
	internal bool empowered;

	internal int empowerTime;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<ResourceConsumptionChance>((byte)3, 0);
		base.Empowerments.AddInfo<ResourceMaximum>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.damage = 52;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<VaryingBones>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Whistle_Sound;
		((BardItem)this).InspirationCost = 1;
	}

	public override void UpdateInventory(Player player)
	{
		if (empowerTime > 600)
		{
			empowerTime = 600;
		}
		else if (empowerTime < 0)
		{
			empowerTime++;
		}
		if (empowered && --empowerTime <= 0)
		{
			empowered = false;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (player.altFunctionUse == 2)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.ScreamWhistle>(), damage, knockback * 20f, ((Entity)player).whoAmI, 15f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				empowered = true;
				SoundStyle val = default(SoundStyle);
				((SoundStyle)(ref val))._002Ector("Terraria/Sounds/Roar_2", (SoundType)0);
				((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
				SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				player.GetModPlayer<ThoriumPlayer>().HealInspiration(player.GetModPlayer<ThoriumPlayer>().bardResourceMax2, false);
			}
			else
			{
				for (int i = 0; i < 3; i++)
				{
					int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 56f, velocity + Utils.NextVector2Circular(Main.rand, (float)(i * 2), (float)(i * 2)), type, damage, knockback, ((Entity)player).whoAmI, (float)i, (float)(empowered ? (i + 1) : 0), 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		return false;
	}

	public override bool AltFunctionUse(Player player)
	{
		if (empowerTime >= 600)
		{
			return !empowered;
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 7 : 9), (float)(ModLoader.HasMod("Look") ? (-14) : (-12))) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
