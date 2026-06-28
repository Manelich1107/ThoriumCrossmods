using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class BeholderBlade : ModItem
{
	private int comboCounter;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(2, 4, false));
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 92;
		((Entity)((ModItem)this).Item).height = 92;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.damage = 160;
		((ModItem)this).Item.knockBack = 5.5f;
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
		((ModItem)this).Item.value = Item.sellPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.noMelee = false;
		((ModItem)this).Item.scale = 1.1f;
		((ModItem)this).Item.crit = 26;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.BeholderBlade>();
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void UpdateInventory(Player player)
	{
		if (player.HeldItem.type != ((ModItem)this).Type || !player.controlUseItem)
		{
			comboCounter = 0;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)comboCounter, (float)((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax)), 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		if (++comboCounter > 3)
		{
			comboCounter = 0;
		}
		return false;
	}

	public override bool MeleePrefix()
	{
		return true;
	}

	public override float UseTimeMultiplier(Player player)
	{
		if (comboCounter != 0)
		{
			if (comboCounter >= 2)
			{
				if (comboCounter != 3)
				{
					return 0.8f;
				}
				return 0.4f;
			}
			return 1.4f;
		}
		return 1f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		if (comboCounter != 0)
		{
			if (comboCounter >= 2)
			{
				if (comboCounter != 3)
				{
					return 0.8f;
				}
				return 0.4f;
			}
			return 1.4f;
		}
		return 1f;
	}

	public override void UseItemHitbox(Player player, ref Rectangle hitbox, ref bool noHitbox)
	{
		noHitbox = true;
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(comboCounter);
	}

	public override void NetReceive(BinaryReader reader)
	{
		comboCounter = reader.ReadInt32();
	}
}
