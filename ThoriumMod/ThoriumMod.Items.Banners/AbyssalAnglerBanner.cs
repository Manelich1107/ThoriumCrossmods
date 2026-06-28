using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class AbyssalAnglerBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<AbyssalAngler2>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<AquaticDepthsBanner>();
		((ModItem)this).Item.placeStyle = 16;
	}
}
