using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Blizzard;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class SnowyOwlBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<SnowyOwl>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerSnow>();
		((ModItem)this).Item.placeStyle = 3;
	}
}
