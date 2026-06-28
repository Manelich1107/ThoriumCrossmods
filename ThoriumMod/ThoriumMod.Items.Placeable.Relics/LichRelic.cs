using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class LichRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 8;
	}
}
