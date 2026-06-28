using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class FreezerBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<Freezer>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerCold>();
		((ModItem)this).Item.placeStyle = 4;
	}
}
