using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ItemToggleVanityTooltipKeyAttribute : TooltipKeyAttribute
{
	public ItemToggleVanityTooltipKeyAttribute()
		: base("$Mods.ThoriumMod.Configs.Common.Tooltips.Vanity")
	{
	}
}
