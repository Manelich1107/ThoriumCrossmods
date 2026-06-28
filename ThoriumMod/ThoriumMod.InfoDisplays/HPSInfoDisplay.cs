using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.InfoDisplays;

public class HPSInfoDisplay : InfoDisplay
{
	public static LocalizedText DisplayValueText { get; private set; }

	public override void SetStaticDefaults()
	{
		DisplayValueText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "DisplayValue", (Func<string>)null);
	}

	public override bool Active()
	{
		if (!Main.LocalPlayer.GetThoriumPlayer().healsPerSecondToggle)
		{
			return false;
		}
		return true;
	}

	public override string DisplayValue(ref Color displayColor, ref Color displayShadowColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int val = Main.LocalPlayer.GetThoriumPlayer().healsPerSecondDisplay;
		if (val <= 0)
		{
			displayColor = InfoDisplay.InactiveInfoTextColor;
		}
		return DisplayValueText.Format(new object[1] { val });
	}
}
