using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class GraniteEnergyStormRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 3;
	}
}
