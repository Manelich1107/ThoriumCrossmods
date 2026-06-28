using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Depths;

public class BubbleMagnet : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.holdStyle = 3;
	}

	public override void HoldStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).direction == 1)
		{
			player.itemLocation.X = ((Entity)player).Center.X + 1f;
			player.itemLocation.Y = ((Entity)player).Center.Y + 2f;
			player.itemRotation = 0.5f;
		}
		else
		{
			player.itemLocation.X = ((Entity)player).Center.X - 1f;
			player.itemLocation.Y = ((Entity)player).Center.Y + 2f;
			player.itemRotation = -0.5f;
		}
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().bubbleMagnet = true;
	}
}
