using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class SoulCorrupterBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<SoulCorrupter>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerCorrupt>();
		((ModItem)this).Item.placeStyle = 5;
	}
}
