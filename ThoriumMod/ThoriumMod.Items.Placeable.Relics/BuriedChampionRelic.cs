using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class BuriedChampionRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 4;
	}
}
