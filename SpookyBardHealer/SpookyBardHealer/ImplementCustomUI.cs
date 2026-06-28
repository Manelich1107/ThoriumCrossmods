using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SpookyBardHealer.UI;
using Terraria.ModLoader;
using ThoriumMod.UI.ResourceBars;

namespace SpookyBardHealer;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ImplementCustomUI : ModSystem
{
	public override void Load()
	{
		try
		{
			if (ModLoader.GetMod("ThoriumMod").Code.GetTypes().First((Type t) => t.Name == "ThoriumInterfaceResources").GetField("Resources", BindingFlags.Static | BindingFlags.NonPublic)
				.GetValue(null) is List<InterfaceResource> ir)
			{
				ir.Add((InterfaceResource)(object)new BigBrotherGauge());
				ir.Add((InterfaceResource)(object)new ScreamWhistleGauge());
			}
		}
		catch
		{
		}
	}
}
