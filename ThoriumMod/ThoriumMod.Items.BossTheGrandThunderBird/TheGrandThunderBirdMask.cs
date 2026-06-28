using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

[LegacyName(new string[] { "BirdMask" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TheGrandThunderBirdMask : BossMaskItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.DrawFullHair[((ModItem)this).Item.headSlot] = true;
		Sets.DrawHead[((ModItem)this).Item.headSlot] = true;
	}
}
