using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class PutridSerpentBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<PutridSerpent>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<AquaticDepthsBanner>();
		((ModItem)this).Item.placeStyle = 12;
	}
}
