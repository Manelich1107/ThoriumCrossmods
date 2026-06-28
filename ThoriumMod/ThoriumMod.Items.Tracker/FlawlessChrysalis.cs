using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "Chrysalis" })]
public class FlawlessChrysalis : ThoriumItem
{
	public static readonly int DamageMult = 25;

	public static readonly int LifeRecovery = 10;

	public static readonly int Boost = 30;

	public static readonly int DurationSeconds = 10;

	public static readonly int CooldownMinutes = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { DamageMult, LifeRecovery, Boost, DurationSeconds, CooldownMinutes });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.accessory = true;
		accessoryType = AccessoryType.HibernationCharm;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accFlawlessChrysalis = true;
	}
}
