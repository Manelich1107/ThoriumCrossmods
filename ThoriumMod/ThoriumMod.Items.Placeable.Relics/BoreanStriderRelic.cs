using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class BoreanStriderRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 6;
	}
}
