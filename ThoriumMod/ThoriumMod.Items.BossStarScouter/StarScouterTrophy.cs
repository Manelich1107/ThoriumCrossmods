using Terraria.ModLoader;

namespace ThoriumMod.Items.BossStarScouter;

[LegacyName(new string[] { "ScouterTrophy" })]
public class StarScouterTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 4;
	}
}
