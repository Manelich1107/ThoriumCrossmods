using Terraria.ModLoader;

namespace ThoriumMod.Items.BossBoreanStrider;

[LegacyName(new string[] { "BoreanTrophy" })]
public class BoreanStriderTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 6;
	}
}
