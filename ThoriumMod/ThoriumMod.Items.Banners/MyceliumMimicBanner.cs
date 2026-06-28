using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class MyceliumMimicBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ((ModNPC)ModContent.GetInstance<MyceliumMimic>()).DisplayName;

	public override void SetStaticDefaults()
	{
		Sets.KillsToBanner[((ModItem)this).Item.type] = 25;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerMushroom>();
		((ModItem)this).Item.placeStyle = 0;
	}
}
