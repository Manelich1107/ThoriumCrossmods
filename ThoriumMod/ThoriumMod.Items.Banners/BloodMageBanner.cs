using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BloodMoon;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

[LegacyName(new string[] { "NecroticImbuerBanner" })]
public class BloodMageBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<BloodMage>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerBloodMoon>();
		((ModItem)this).Item.placeStyle = 6;
	}
}
