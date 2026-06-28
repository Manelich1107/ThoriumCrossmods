using Terraria.ModLoader;

namespace ThoriumMod.Items.BossThePrimordials;

[LegacyName(new string[] { "RagTrophy" })]
public class ThePrimordialsTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 8;
	}
}
