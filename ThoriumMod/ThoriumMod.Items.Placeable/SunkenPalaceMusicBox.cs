using System;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "PalaceMusicBox" })]
public class SunkenPalaceMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { SunkenPalaceText });

	public static LocalizedText SunkenPalaceText { get; private set; }

	public override void SafeSetStaticDefaults()
	{
		SunkenPalaceText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SunkenPalace", (Func<string>)null);
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.placeStyle = 6;
	}
}
