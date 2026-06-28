using RagnarokMod.Buffs;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Common.GlobalItems;

public class ApplyOnUse : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation)
	{
		ModItem modItem = entity.ModItem;
		ThoriumItem item = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		return item != null && item.radiantLifeCost > 0;
	}

	public override bool? UseItem(Item item, Player player)
	{
		if (player.GetRagnarokModPlayer().leviathanHeart && PlayerHelper.GetThoriumPlayer(player).darkAura)
		{
			player.AddBuff(ModContent.BuffType<LeviathanHeartBubbleCorrupted>(), 300, true, false);
		}
		return ((GlobalItem)this).UseItem(item, player);
	}
}
