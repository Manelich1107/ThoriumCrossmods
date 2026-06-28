using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossViscount;

public class GrimPointer : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.rare = 1;
	}

	public override void UpdateInventory(Player player)
	{
		if (((ModItem)this).Item == player.HeldItem)
		{
			player.GetThoriumPlayer().holdingGrimPointer.Set(((ModItem)this).Item);
		}
	}
}
