using System;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Banners;

public class CoinBagBanner : BannerItemBase
{
	public override LocalizedText NPCNameText => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NPCNameText", (Func<string>)null);

	public override void SetStaticDefaults()
	{
		Sets.KillsToBanner[((ModItem)this).Item.type] = 25;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<MonsterBannerCave>();
		((ModItem)this).Item.placeStyle = 7;
	}
}
