using Terraria.ModLoader;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

[LegacyName(new string[] { "ThunderBirdTrophy" })]
public class TheGrandThunderBirdTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 0;
	}
}
