using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GreedyMagnet : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.holdStyle = 3;
	}

	public override void HoldStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation.X = ((Entity)player).Center.X + (float)((Entity)player).direction;
		player.itemLocation.Y = ((Entity)player).Center.Y + 2f;
		player.itemRotation = (float)((Entity)player).direction * 0.5f;
	}

	public override void HoldItem(Player player)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (player.dead)
		{
			return;
		}
		for (int j = 0; j < Main.maxItems; j++)
		{
			Item item = Main.item[j];
			if (!((Entity)item).active || item.shimmerTime != 0f || item.noGrabDelay != 0 || (item.shimmered && ((Vector2)(ref ((Entity)item).velocity)).LengthSquared() >= 0.040000003f) || ItemLoader.GrabStyle(item, player) || !ItemLoader.CanPickup(item, player))
			{
				continue;
			}
			Vector2 distance = ((Entity)player).Center - ((Entity)item).Center;
			float length = ((Vector2)(ref distance)).Length();
			float radius = 700f;
			if (length > radius)
			{
				continue;
			}
			bool canGrabNetMode = true;
			if (Main.netMode != 0 && item.instanced)
			{
				canGrabNetMode &= item.playerIndexTheItemIsReservedFor == ((Entity)player).whoAmI;
			}
			if (canGrabNetMode)
			{
				item.beingGrabbed = true;
				item.shimmered = false;
				MergeNearbyItems(player, item, j);
				float velo = 13f;
				Vector2 normalizedDistance = distance;
				velo += 2f * (1f - length / radius);
				if (length > 0f)
				{
					normalizedDistance /= length;
				}
				normalizedDistance *= velo;
				float accel = 5f;
				((Entity)item).velocity = (((Entity)item).velocity * (accel - 1f) + normalizedDistance) / accel;
			}
		}
	}

	private static void MergeNearbyItems(Player player, Item item, int itemWhoAmI)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		bool canMerge = true;
		int type = item.type;
		if (Sets.CommonCoin[type] || Sets.NebulaPickup[type])
		{
			canMerge = false;
		}
		if (!canMerge || item.playerIndexTheItemIsReservedFor != Main.myPlayer || !item.CanCombineStackInWorld() || item.stack >= item.maxStack || ((Entity)player).DistanceSQ(((Entity)item).Center) > (float)(Player.defaultItemGrabRange * Player.defaultItemGrabRange))
		{
			return;
		}
		for (int j = itemWhoAmI + 1; j < Main.maxItems; j++)
		{
			Item otherItem = Main.item[j];
			if (((Entity)otherItem).active && otherItem.type == type && otherItem.stack > 0 && otherItem.playerIndexTheItemIsReservedFor == item.playerIndexTheItemIsReservedFor && ItemLoader.CanStackInWorld(item, otherItem) && Math.Abs(((Entity)item).Center.X - ((Entity)otherItem).Center.X) + Math.Abs(((Entity)item).Center.Y - ((Entity)otherItem).Center.Y) < 30f)
			{
				((Entity)item).position = (((Entity)item).position + ((Entity)otherItem).position) / 2f;
				((Entity)item).velocity = (((Entity)item).velocity + ((Entity)otherItem).velocity) / 2f;
				int otherStack = otherItem.stack;
				if (otherStack > item.maxStack - item.stack)
				{
					otherStack = item.maxStack - item.stack;
				}
				otherItem.stack -= otherStack;
				item.stack += otherStack;
				if (otherItem.stack <= 0)
				{
					otherItem.SetDefaults(0);
					((Entity)otherItem).active = false;
				}
				if (Main.netMode != 0 && item.playerIndexTheItemIsReservedFor == Main.myPlayer)
				{
					NetMessage.SendData(21, -1, -1, (NetworkText)null, itemWhoAmI, 0f, 0f, 0f, 0, 0, 0);
					NetMessage.SendData(21, -1, -1, (NetworkText)null, j, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
	}
}
