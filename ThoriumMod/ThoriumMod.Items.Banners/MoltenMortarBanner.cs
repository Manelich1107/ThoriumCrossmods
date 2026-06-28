using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class MoltenMortarBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<MoltenMortar>()).DisplayName;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerUnderworld>();
		((ModItem)this).Item.placeStyle = 1;
	}
}
