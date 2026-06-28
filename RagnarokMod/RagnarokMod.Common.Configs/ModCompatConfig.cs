using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace RagnarokMod.Common.Configs;

public class ModCompatConfig : ModConfig
{
	[Header("ModCompat")]
	[DefaultValue(CalamityBardHealer_selection_mode.Ragnarok)]
	[ReloadRequired]
	public CalamityBardHealer_selection_mode item_deduplication_mode;

	public override ConfigScope Mode => (ConfigScope)0;
}
