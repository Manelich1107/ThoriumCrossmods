using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class PatchWerkRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 11;
	}
}
