using System;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class VanityToggleLabelArgsAttribute : LabelArgsAttribute
{
	public VanityToggleLabelArgsAttribute(string name)
		: base(new object[2]
		{
			name,
			"$Items." + name + ".VanityConfigName"
		})
	{
		Language.GetOrRegister("Mods.ThoriumMod.Items." + name + ".VanityConfigName", (Func<string>)null);
	}
}
