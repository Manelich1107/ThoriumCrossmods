using System;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable;

public class MiniBossMusicBox : MusicBoxItemBase
{
	public override LocalizedText DisplayName => MusicBoxItemBase.MusicBoxText.WithFormatArgs(new object[1] { MiniBossText });

	public static LocalizedText MiniBossText { get; private set; }

	public override void SafeSetStaticDefaults()
	{
		MiniBossText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "MiniBoss", (Func<string>)null);
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 12;
	}
}
