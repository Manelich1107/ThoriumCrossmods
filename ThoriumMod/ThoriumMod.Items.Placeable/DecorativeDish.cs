using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Placeable;

public class DecorativeDish : ModItem
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.ItemPlaceStyleCycleData[((ModItem)this).Type] = new PlaceStyleCycleData(24, (Player player) => player.GetThoriumPlayer().decorativeDishCycle, delegate(Player player, int count)
		{
			player.GetThoriumPlayer().decorativeDishCycle = count;
		});
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<DecorativeDishTile>(), 0);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		ThoriumPlayer thoriumPlayer = default(ThoriumPlayer);
		if (Main.netMode != 2 && Main.LocalPlayer.TryGetModPlayer<ThoriumPlayer>(ref thoriumPlayer))
		{
			((ModItem)this).Item.placeStyle = thoriumPlayer.decorativeDishCycle;
		}
	}
}
