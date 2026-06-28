using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BloodMoon;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

[LegacyName(new string[] { "WargBanner" })]
public class BloodyWargBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<BloodyWarg>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerBloodMoon>();
		((ModItem)this).Item.placeStyle = 5;
	}
}
