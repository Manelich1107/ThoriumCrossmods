using System;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class VanityToggleTooltipArgsAttribute : TooltipArgsAttribute
{
	public VanityToggleTooltipArgsAttribute(string name)
		: base(new object[1] { "$Items." + name + ".VanityConfigName" })
	{
		Language.GetOrRegister("Mods.ThoriumMod.Items." + name + ".VanityConfigName", (Func<string>)null);
	}
}
