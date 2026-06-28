using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class FanLetter : BardItem
{
	public static readonly int MaxInspiration = 3;

	public static LocalizedText CommonDisplayNameText { get; private set; }

	public static LocalizedText CommonTooltipText { get; private set; }

	public override LocalizedText DisplayName => CommonDisplayNameText;

	public override LocalizedText Tooltip => CommonTooltipText.WithFormatArgs(new object[1] { MaxInspiration });

	public override void SetStaticDefaults()
	{
		if (CommonDisplayNameText == null)
		{
			CommonDisplayNameText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<FanLetter>(), "DisplayName", (Func<string>)null);
		}
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<FanLetter>(), "Tooltip", (Func<string>)null);
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().bardResourceMax2 += MaxInspiration;
	}
}
