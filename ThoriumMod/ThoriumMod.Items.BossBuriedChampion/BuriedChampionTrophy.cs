using Terraria.ModLoader;

namespace ThoriumMod.Items.BossBuriedChampion;

[LegacyName(new string[] { "ChampionTrophy" })]
public class BuriedChampionTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 9;
	}
}
