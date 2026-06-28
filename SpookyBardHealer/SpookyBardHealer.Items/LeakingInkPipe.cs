using SpookyBardHealer.Buffs;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace SpookyBardHealer.Items;

public class LeakingInkPipe : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.value = Item.buyPrice(0, 15, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateEquip(Player player)
	{
		int b = ModContent.BuffType<InkLeaking>();
		if (!player.HasBuff(b))
		{
			ModItem modItem = player.HeldItem.ModItem;
			BardItem instrument = (BardItem)(object)((modItem is BardItem) ? modItem : null);
			if (instrument != null && (player.GetModPlayer<ThoriumPlayer>().bardResource < instrument.InspirationCost || player.GetModPlayer<ThoriumPlayer>().bardResource == 0))
			{
				player.AddBuff(b, 300, true, false);
			}
		}
	}
}
