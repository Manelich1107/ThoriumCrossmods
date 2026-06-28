using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

[LegacyName(new string[] { "LivingHemorageBanner" })]
public class LivingHemorrhageBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<LivingHemorrhage>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerCrimson>();
		((ModItem)this).Item.placeStyle = 0;
	}
}
