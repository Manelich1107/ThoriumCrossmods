using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AutoTuner : BardItem
{
	public static readonly int MaxInspiration = 2;

	public static readonly int LevelIncreaseChance = 10;

	public static readonly float CooldownSeconds = 2.5f;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { MaxInspiration, LevelIncreaseChance, CooldownSeconds });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardResourceMax2 += MaxInspiration;
		thoriumPlayer.accAutoTuner = true;
	}
}
