using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ItemToggleOtherTooltipKeyAttribute : TooltipKeyAttribute
{
	public ItemToggleOtherTooltipKeyAttribute()
		: base("$Mods.ThoriumMod.Configs.Common.Tooltips.Other")
	{
	}
}
