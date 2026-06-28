using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

[LegacyName(new string[] { "GoldWorgBanner" })]
public class GoldLycanBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<GildedLycan>()).DisplayName;

	public override void SetStaticDefaults()
	{
		Sets.KillsToBanner[((ModItem)this).Item.type] = 25;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerCave>();
		((ModItem)this).Item.placeStyle = 5;
	}
}
