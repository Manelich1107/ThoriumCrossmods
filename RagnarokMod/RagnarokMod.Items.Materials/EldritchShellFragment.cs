using CalamityMod.Items;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Materials;

public class EldritchShellFragment : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 10;
		((Entity)((ModItem)this).Item).height = 10;
		((ModItem)this).Item.scale = 0.33f;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityYellowBuyPrice;
		((ModItem)this).Item.rare = 8;
	}
}
