using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CataclysmicsGarb : DevItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.accessory = true;
	}
}
