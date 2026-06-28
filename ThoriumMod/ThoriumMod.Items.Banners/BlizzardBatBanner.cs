using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Blizzard;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class BlizzardBatBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<BlizzardBat>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerSnow>();
		((ModItem)this).Item.placeStyle = 2;
	}
}
