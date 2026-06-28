using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

[LegacyName(new string[] { "CrownBanner" })]
public class CrownofThornsBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<CrownofThorns>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<AquaticDepthsBanner>();
		((ModItem)this).Item.placeStyle = 8;
	}
}
