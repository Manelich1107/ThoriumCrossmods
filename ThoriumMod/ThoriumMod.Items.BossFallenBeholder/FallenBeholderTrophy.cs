using Terraria.ModLoader;

namespace ThoriumMod.Items.BossFallenBeholder;

[LegacyName(new string[] { "BeholderTrophy" })]
public class FallenBeholderTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 5;
	}
}
