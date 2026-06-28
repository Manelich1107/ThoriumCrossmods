using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class UFOBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<UFO>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerMeteor>();
		((ModItem)this).Item.placeStyle = 1;
	}
}
