using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

public class TheseusThread : ModItem
{
	public override void SetDefaults()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item6;
		((ModItem)this).Item.useTime = 60;
		((ModItem)this).Item.useAnimation = 60;
		((ModItem)this).Item.useStyle = 4;
	}

	public override bool? UseItem(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			DoTeleport(player);
		}
		return true;
	}

	public static void DoTeleport(Player player)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			player.DoSpecialTeleport(default(Vector2), ThoriumTeleportType.TheseusThread, broadcast: true);
		}
	}
}
