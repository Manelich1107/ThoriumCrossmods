using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[LegacyName(new string[] { "OrnateGypsyAntlers" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WildAntlers : DevItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.DrawFullHair[((ModItem)this).Item.headSlot] = true;
	}
}
