using Terraria.ModLoader;

namespace ThoriumMod.Items.Placeable.Relics;

public class ForgottenOneRelic : RelicItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 9;
	}
}
