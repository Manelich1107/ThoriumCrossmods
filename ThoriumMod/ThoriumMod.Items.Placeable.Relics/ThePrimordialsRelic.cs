using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

[LegacyName(new string[] { "PrimordialsRelic" })]
public class ThePrimordialsRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 10;
	}
}
