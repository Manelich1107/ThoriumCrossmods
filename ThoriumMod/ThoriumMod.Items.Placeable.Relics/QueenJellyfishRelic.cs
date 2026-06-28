using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class QueenJellyfishRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 1;
	}
}
