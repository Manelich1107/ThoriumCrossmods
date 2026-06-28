using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public class IncubatedEgg : ThoriumItem
{
	public static readonly int AccDamage = 14;

	public static readonly int SummonChance = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { SummonChance });

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accIncubatedEgg = true;
	}
}
