using System;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class HallucinationBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NPCNameText", (Func<string>)null);

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<AquaticDepthsBanner>();
		((ModItem)this).Item.placeStyle = 10;
	}
}
