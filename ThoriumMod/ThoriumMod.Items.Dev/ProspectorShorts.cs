using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ProspectorShorts : DevItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.HidesBottomSkin[((ModItem)this).Item.legSlot] = true;
	}
}
