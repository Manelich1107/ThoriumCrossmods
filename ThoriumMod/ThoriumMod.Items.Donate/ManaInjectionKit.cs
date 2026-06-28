using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class ManaInjectionKit : ThoriumItem
{
	public static readonly int ManaCost = 25;

	public static readonly int MaxPercentage = 40;

	public static readonly int MaxBuffTime = 600;

	public static readonly int TimeLeftScaleFactor = MaxBuffTime / MaxPercentage;

	public static LocalizedText ManaPotionTooltipText { get; private set; }

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { ManaCost, MaxPercentage });

	public override void SetStaticDefaults()
	{
		ManaPotionTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ManaPotionTooltip", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accManaInjectionKit = true;
		player.buffImmune[94] = true;
	}
}
