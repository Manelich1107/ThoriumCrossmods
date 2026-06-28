using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class HellBringerMimicBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<HellBringerMimic>()).DisplayName;

	public override void SetStaticDefaults()
	{
		Sets.KillsToBanner[((ModItem)this).Item.type] = 25;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerUnderworld>();
		((ModItem)this).Item.placeStyle = 5;
	}
}
