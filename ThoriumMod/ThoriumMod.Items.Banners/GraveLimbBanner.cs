using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BloodMoon;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class GraveLimbBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<GraveLimb>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerBloodMoon>();
		((ModItem)this).Item.placeStyle = 1;
	}
}
