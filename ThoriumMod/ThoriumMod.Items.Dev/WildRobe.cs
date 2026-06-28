using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[LegacyName(new string[] { "OrnateGypsyRobe" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WildRobe : DevItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
	}
}
