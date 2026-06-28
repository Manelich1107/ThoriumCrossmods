using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class DarkGate : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.AllyAndPlayer;
		healAmount = 10;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 50;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 35, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.UseSound = SoundID.Item104;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DarkGatePro>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override Vector2? HoldoutOrigin()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(2f, 2f);
	}

	public override bool CanUseItem(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return Collision.CanHit(((Entity)player).Center, 1, 1, Main.MouseWorld, 1, 1);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		int gateType = ModContent.ProjectileType<DarkGatePro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == Main.myPlayer && projectile.type == gateType)
			{
				projectile.Kill();
			}
		}
		DarkGatePro.Spawn(player);
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		base.ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		int index = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index = m;
				break;
			}
		}
		list.Insert(index + 2, new TooltipLine(((ModType)this).Mod, "HealerAmount", "The gateways can only be used by players every " + (12.0 - 0.5 * (double)modPlayer.healBonus) + " second(s)"));
	}

	public static void DoTeleport(Player player)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		int darkGateProType = ModContent.ProjectileType<DarkGatePro>();
		float minDistSQ = 6400f;
		int closestIndex = Main.maxProjectiles;
		Dictionary<int, int> gateToOwner = new Dictionary<int, int>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.type == darkGateProType)
			{
				gateToOwner[i] = projectile.owner;
				float distSQ = ((Entity)projectile).DistanceSQ(((Entity)player).Center);
				if (distSQ < minDistSQ)
				{
					closestIndex = i;
					minDistSQ = distSQ;
				}
			}
		}
		if (closestIndex == Main.maxProjectiles)
		{
			return;
		}
		Projectile obj = Main.projectile[closestIndex];
		DarkGatePro darkGatePro = obj.ModProjectile as DarkGatePro;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (((Entity)obj).DistanceSQ(Main.MouseWorld) < 6400f)
		{
			player.cursorItemIconID = ModContent.ItemType<DarkGate>();
			player.cursorItemIconEnabled = true;
			if (gateToOwner.Count > 2 && gateToOwner.TryGetValue(closestIndex, out var owner))
			{
				player.cursorItemIconText = "\n" + Main.player[owner].name + "'s Gateway";
			}
			else
			{
				player.cursorItemIconText = "";
			}
			thoriumPlayer.itemDarkGate = true;
		}
		else
		{
			thoriumPlayer.itemDarkGate = false;
		}
		int chaosStateType = ModContent.BuffType<ChaosState>();
		if (thoriumPlayer.itemDarkGate && Main.mouseRight && Main.mouseRightRelease && !player.HasBuff(chaosStateType))
		{
			player.DoSpecialTeleport(darkGatePro.Destination, ThoriumTeleportType.DarkGate, broadcast: true);
			player.AddBuff(chaosStateType, darkGatePro.Timer, false, false);
			player.HealLife(darkGatePro.Heal);
		}
	}
}
