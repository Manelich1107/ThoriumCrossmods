using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

[LegacyName(new string[] { "GrandThunderBirdRelic" })]
public class TheGrandThunderBirdRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 0;
	}
}
