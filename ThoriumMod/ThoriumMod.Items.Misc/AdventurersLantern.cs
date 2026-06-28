using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "Lantern" })]
public class AdventurersLantern : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.holdStyle = 3;
	}

	public override void HoldStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation.X = ((Entity)player).Center.X + (float)(((Entity)player).direction * 6);
		player.itemLocation.Y = ((Entity)player).Center.Y + 8f;
	}

	public override void HoldItem(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)player).Center, 0.75f, 0.75f, 0.75f);
		player.GetThoriumPlayer().adventurersLantern.Set(((ModItem)this).Item);
	}
}
