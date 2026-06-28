using CalamityMod;
using CalamityMod.Items;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.RevItems;

public class GoldenBatDroppings : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityOrangeBuyPrice;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
		CalamityUtils.Calamity(((ModItem)this).Item).revengeanceItem = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.statCoinDrops += 0.25f;
		player.GetRagnarokModPlayer().batpoop = true;
		if (CalamityUtils.Calamity(player).rageModeActive)
		{
			thoriumPlayer.statCoinDrops += 0.25f;
		}
	}
}
