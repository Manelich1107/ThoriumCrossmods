using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class StarScouterRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 5;
	}
}
