using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Blizzard;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class SnowElementalBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<SnowElemental>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerSnow>();
		((ModItem)this).Item.placeStyle = 5;
	}
}
