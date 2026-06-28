using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
[LegacyName(new string[] { "DeluxeHalcandranBow" })]
public class HalcandranDeluxeApparel : DevItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.accessory = true;
	}
}
