using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class IllusionistRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 13;
	}
}
