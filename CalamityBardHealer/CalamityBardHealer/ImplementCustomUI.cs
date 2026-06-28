using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityBardHealer.UI;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.UI.ResourceBars;

namespace CalamityBardHealer;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ImplementCustomUI : ModSystem
{
	public override void Load()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Type t = ModLoader.GetMod("ThoriumMod").Code.GetTypes().First((Type type) => type.Name == "ThoriumInterfaceResources");
			t.GetField("LastScreenSize", BindingFlags.Static | BindingFlags.NonPublic).SetValue(t, (object)new Vector2((float)Main.screenWidth, (float)Main.screenHeight));
			t.GetField("LastMapFullscreen", BindingFlags.Static | BindingFlags.NonPublic).SetValue(t, false);
			if (t.GetField("Resources", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) is List<InterfaceResource> ir)
			{
				ir.Add((InterfaceResource)(object)new CosmicSong());
				ir.Add((InterfaceResource)(object)new DoomsdayCatharsis());
			}
		}
		catch
		{
		}
	}
}
