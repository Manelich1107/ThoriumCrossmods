using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ItemToggleAccessoryTooltipKeyAttribute : TooltipKeyAttribute
{
	public ItemToggleAccessoryTooltipKeyAttribute()
		: base("$Mods.ThoriumMod.Configs.Common.Tooltips.Accessory")
	{
	}
}
