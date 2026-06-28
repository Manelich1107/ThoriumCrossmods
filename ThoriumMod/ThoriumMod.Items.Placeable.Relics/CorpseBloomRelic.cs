using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class CorpseBloomRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 12;
	}
}
