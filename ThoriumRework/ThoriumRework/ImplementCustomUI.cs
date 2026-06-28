using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.UI.ResourceBars;
using ThoriumRework.UI;

namespace ThoriumRework;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ImplementCustomUI : ModSystem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (!ModContent.GetInstance<CompatConfig>().masterDrops && !ModContent.GetInstance<CompatConfig>().extraItems)
		{
			return ModContent.GetInstance<ItemReworksConfig>().ThoriumArmor;
		}
		return true;
	}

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
				if (ModContent.GetInstance<CompatConfig>().masterDrops)
				{
					ir.Add((InterfaceResource)(object)new RedCrescentGauge());
					ir.Add((InterfaceResource)(object)new PocketEnergyStormGauge());
				}
				if (ModContent.GetInstance<CompatConfig>().extraItems)
				{
					ir.Add((InterfaceResource)(object)new AggregateGauge());
				}
				if (ModContent.GetInstance<ItemReworksConfig>().ThoriumArmor)
				{
					ir.Add((InterfaceResource)(object)new ThoriumArmorGauge());
				}
			}
		}
		catch
		{
		}
	}
}
