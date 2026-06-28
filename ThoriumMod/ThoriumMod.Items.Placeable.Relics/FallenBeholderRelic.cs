using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class FallenBeholderRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 7;
	}
}
