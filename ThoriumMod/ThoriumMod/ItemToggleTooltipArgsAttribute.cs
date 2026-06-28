using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ItemToggleTooltipArgsAttribute : TooltipArgsAttribute
{
	public ItemToggleTooltipArgsAttribute(string name)
		: base(new object[1] { "$Items." + name + ".DisplayName" })
	{
	}
}
