using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossFallenBeholder;

[LegacyName(new string[] { "LichGaze" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BeholderGaze : ThoriumItem
{
	public static readonly int DurationSeconds = 10;

	public static readonly int CooldownMinutes = 1;

	public static readonly int DamageLoss = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { DurationSeconds, CooldownMinutes, DamageLoss });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().beholderGaze = true;
	}
}
